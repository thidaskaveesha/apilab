/*
    🥋 Thidas Kaveesha Senavirathna | SWE Intern @ Seylan Bank PLC            
    File   : LoginRequest.cs                        
    Layer  : Infastructure -> Active Directory           
    Purpose: provide services to authenticate users and get user details from AD
    Date   : 13-Feb-2026                          
        
    Keep calm and kick bugs!                                                            
 */
using apilab_svs.Application.DTOs;
using apilab_svs.Application.Interfaces;
using System.DirectoryServices;
using System.Text.RegularExpressions;

namespace apilab_svs.Infrastructure.Data
{
    public class ADService : IAdService
    {
        private readonly string _ldapPath = "LDAP://seylan.ad";
        private readonly AuthenticationTypes _authType = AuthenticationTypes.Secure;

        #region Authenticate User
        public SeylanAdUser AuthenticateUser(string username, string password)
        {
            SeylanAdUser user = new SeylanAdUser();

            try
            {
                // Bind with provided credentials (this validates password)
                using (DirectoryEntry entry = new DirectoryEntry(_ldapPath, username, password, _authType))
                {
                    // Force authentication
                    object nativeObject = entry.NativeObject;

                    // If bind succeeds, fetch user details
                    return GetUserDetails(username, username, password);
                }
            }
            catch (DirectoryServicesCOMException ex)
            {
                user.IsValid = false;
                user.ErrorMsg = GetLDAPErrorMessage(ex);
            }
            catch (Exception ex)
            {
                user.IsValid = false;
                user.ErrorMsg = ex.Message;
            }

            return user;
        }
        #endregion

        #region  Get User Details (Any User)
        public SeylanAdUser GetUserDetails(string samAccountName, string bindUsername = null, string bindPassword = null)
        {
            SeylanAdUser user = new SeylanAdUser();

            try
            {
                using (DirectoryEntry entry = new DirectoryEntry(_ldapPath, bindUsername, bindPassword, _authType))
                using (DirectorySearcher searcher = new DirectorySearcher(entry))
                {
                    searcher.Filter = $"(samaccountname={samAccountName})";
                    searcher.PropertiesToLoad.Add("cn");
                    searcher.PropertiesToLoad.Add("employeeid");
                    searcher.PropertiesToLoad.Add("distinguishedname");
                    searcher.PropertiesToLoad.Add("department");
                    searcher.PropertiesToLoad.Add("mail");

                    SearchResult result = searcher.FindOne();

                    if (result != null)
                    {
                        user.IsValid = true;
                        user.UserID = samAccountName;
                        user.UserName = result.Properties["cn"]?[0]?.ToString();
                        user.Department = result.Properties["department"]?[0]?.ToString();
                        user.Email = result.Properties["mail"]?[0]?.ToString();

                        if (result.Properties.Contains("employeeid"))
                            user.UserStaffNo = result.Properties["employeeid"][0].ToString();

                        if (result.Properties.Contains("distinguishedname"))
                            user.Branch = ExtractBranch(result.Properties["distinguishedname"][0].ToString());
                    }
                    else
                    {
                        user.IsValid = false;
                        user.ErrorMsg = "User not found.";
                    }
                }
            }
            catch (Exception ex)
            {
                user.IsValid = false;
                user.ErrorMsg = ex.Message;
            }

            return user;
        }
        #endregion

        #region Helper - Extract Branch
        private string ExtractBranch(string distinguishedName)
        {
            if (string.IsNullOrEmpty(distinguishedName))
                return "";

            string branch = "";
            string[] temp = distinguishedName.Split('=');

            if (temp.Length > 8)
            {
                branch = $"({temp[3]} {temp[4]} {temp[5]})";
            }
            branch = branch.Replace(",OU", "");

            return branch;
        }

        #endregion

        #region LDAP Error Handling (Your Existing Logic)
        private string GetLDAPErrorMessage(DirectoryServicesCOMException exc)
        {
            if ((uint)exc.ExtendedError == 2148074252)
            {
                LDAPErrors errorCode = ParseLDAPErrorCode(exc.ExtendedErrorMessage);

                return errorCode switch
                {
                    LDAPErrors.ERROR_PASSWORD_EXPIRED => "Your domain password has expired.",
                    LDAPErrors.ERROR_LOGON_FAILURE => "Invalid user ID or password.",
                    LDAPErrors.ERROR_ACCOUNT_LOCKED_OUT => "Domain user ID has been locked out.",
                    LDAPErrors.ERROR_ACCOUNT_EXPIRED => "Domain user ID has expired.",
                    LDAPErrors.ERROR_PASSWORD_MUST_CHANGE => "You must change your domain password.",
                    _ => "An unknown authentication error occurred."
                };
            }

            return "An error occurred while accessing the LDAP directory.";
        }

        private LDAPErrors ParseLDAPErrorCode(string errorMessage)
        {
            if (string.IsNullOrEmpty(errorMessage))
                return 0;

            Match match = Regex.Match(errorMessage, @"data (?<errCode>[0-9A-Fa-f]+),");
            if (match.Success)
            {
                string errCodeHex = match.Groups["errCode"].Value;
                return (LDAPErrors)Convert.ToInt32(errCodeHex, 16);
            }

            return 0;
        }

        private enum LDAPErrors
        {
            ERROR_LOGON_FAILURE = 0x52e,
            ERROR_PASSWORD_EXPIRED = 0x532,
            ERROR_ACCOUNT_EXPIRED = 0x701,
            ERROR_PASSWORD_MUST_CHANGE = 0x773,
            ERROR_ACCOUNT_LOCKED_OUT = 0x775,
        }
        #endregion
    }
}
