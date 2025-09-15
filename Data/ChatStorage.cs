using System.Text.Json;

public static class ChatStorage
{
    public static string FilePath { get; set; } = "chat.json";
    private static readonly object _lock = new();
    public static List<Message> GetMessages()
    {
        lock (_lock)
        {
            if (!File.Exists(FilePath)) return new List<Message>();
            var json = File.ReadAllText(FilePath);
            return string.IsNullOrWhiteSpace(json)
                ? new List<Message>()
                : JsonSerializer.Deserialize<List<Message>>(json) ?? new List<Message>();
        }
    }

    public static void AddMessage(Message msg)
    {
        lock (_lock)
        {
            List<Message> messages;
            if (!File.Exists(FilePath)) messages = new List<Message>();
            else
            {
                var json = File.ReadAllText(FilePath);
                messages = string.IsNullOrWhiteSpace(json)
                    ? new List<Message>()
                    : JsonSerializer.Deserialize<List<Message>>(json) ?? new List<Message>();
            }

            messages.Add(msg);
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(FilePath, JsonSerializer.Serialize(messages, options));
        }
    }
}