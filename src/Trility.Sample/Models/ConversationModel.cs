namespace Trility.Sample.Models;

public class ConversationModel:ConversationRequestModel
{
    public Citation[] Citations { get; set; }
    public string Role { get; set; }
}