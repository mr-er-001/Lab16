// Notice that MessageService does not create EmailSender or SmsSender.
// It receives the dependency through its constructor.
public class MessageService
{
    private readonly IMessageSender _sender;

    public MessageService(IMessageSender sender)
    {
        _sender = sender;
    }

    public void Notify()
    {
        _sender.SendMessage("Welcome to DI Pattern!");
    }
}
