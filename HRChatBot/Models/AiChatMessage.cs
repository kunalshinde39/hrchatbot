using HRChatBot.Enums;

namespace HRChatBot.Models;

public class AiChatMessage(AiChatMessageType type, string text)
{
    public AiChatMessageType Type { get; set; } = type;

    public string Text { get; set; } = text;
}
