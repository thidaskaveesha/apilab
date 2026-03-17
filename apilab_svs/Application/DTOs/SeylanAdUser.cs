/*                                                                  
   🥋 Thidas Kaveesha Senavirathna | SWE Intern @ Seylan Bank PLC            
   File   : LoginRequest.cs                        
   Layer  : Domain -> Model           
   Purpose: provide model for ADUser in ADService
   Date   : 13-Feb-2026                          
      
   Keep calm and kick bugs!                                                            
 */
namespace apilab_svs.Application.DTOs
{
    public class SeylanAdUser
    {
        public bool IsValid { get; set; }
        public string UserName { get; set; }
        public string UserID { get; set; }
        public string ErrorMsg { get; set; }
        public string UserStaffNo { get; set; }
        public string Branch { get; set; }
        public string Department { get; set; }
        public string Email {get; set;}
    }
}
