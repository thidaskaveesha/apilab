using System.Text.Json;

public class ExecuteApiRequest
{
    public int ApiId { get; set; }
    public string ApiKey { get; set; } = string.Empty;
    public JsonElement Parameters { get; set; }
}