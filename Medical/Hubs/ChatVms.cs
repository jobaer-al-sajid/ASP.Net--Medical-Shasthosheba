namespace Medical.ViewModels;

public class ChatListItem
{
    public string OtherId { get; set; } = "";
    public string Name { get; set; } = "";
    public string LastText { get; set; } = "";
    public DateTime LastAtUtc { get; set; }
    public int Unread { get; set; }
}

public class ChatMsgVm
{
    public bool Mine { get; set; }
    public string Text { get; set; } = "";
    public DateTime SentAtUtc { get; set; }
}

public class ChatRoomVm
{
    public string MyId { get; set; } = "";
    public string OtherId { get; set; } = "";
    public string OtherName { get; set; } = "";
    public List<ChatMsgVm> Messages { get; set; } = new();
}