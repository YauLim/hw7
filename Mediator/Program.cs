public interface IMediator
{
    void Register(User user);
    void Unregister(User user);
    void SendBroadcastMessage(string message, User sender);
    void SendPrivateMessage(string message, User sender, string receiverName);
}

public abstract class User
{
    protected IMediator _mediator;
    public string Name { get; }

    protected User(string name)
    {
        Name = name;
    }

    public void SetMediator(IMediator mediator)
    {
        _mediator = mediator;
    }

    public abstract void Send(string message);
    public abstract void SendPrivate(string message, string receiverName);
    public abstract void Receive(string message);
}

public class ChatUser : User
{
    public ChatUser(string name) : base(name) { }

    public override void Send(string message)
    {
        if (_mediator != null)
        {
            Console.WriteLine($"{Name} отправляет всем: \"{message}\"");
            _mediator.SendBroadcastMessage(message, this);
        }
        else
        {
            Console.WriteLine($"[Ошибка]: {Name} не является частью чата и не может отправить сообщение.");
        }
    }

    public override void SendPrivate(string message, string receiverName)
    {
        if (_mediator != null)
        {
            Console.WriteLine($"{Name} отправляет личное сообщение для {receiverName}: \"{message}\"");
            _mediator.SendPrivateMessage(message, this, receiverName);
        }
         else
        {
            Console.WriteLine($"[Ошибка]: {Name} не является частью чата и не может отправить сообщение.");
        }
    }

    public override void Receive(string message)
    {
        Console.WriteLine($"{Name} получает: \"{message}\"");
    }
}

public class ChatRoom : IMediator
{
    private readonly Dictionary<string, User> _users = new Dictionary<string, User>();

    public void Register(User user)
    {
        if (!_users.ContainsKey(user.Name))
        {
            _users[user.Name] = user;
            user.SetMediator(this);
            this.SendBroadcastMessage($"{user.Name} присоединился к чату.", user);
        }
    }

    public void Unregister(User user)
    {
        if (_users.ContainsKey(user.Name))
        {
            _users.Remove(user.Name);
            user.SetMediator(null);
            this.SendBroadcastMessage($"{user.Name} покинул чат.", user);
        }
    }

    public void SendBroadcastMessage(string message, User sender)
    {
        foreach (var user in _users.Values)
        {
            if (user != sender)
            {
                user.Receive(message);
            }
        }
    }

    public void SendPrivateMessage(string message, User sender, string receiverName)
    {
        if (_users.TryGetValue(receiverName, out User receiver))
        {
            if (receiver != sender)
            {
                receiver.Receive($"[Личное от {sender.Name}]: {message}");
            }
        }
        else
        {
            sender.Receive($"[Система]: Пользователь с именем '{receiverName}' не найден.");
        }
    }
}

public class ChatDemo
{
    public static void Main(string[] args)
    {
        ChatRoom chatRoom = new ChatRoom();

        User user1 = new ChatUser("User1");
        User user2 = new ChatUser("User2");
        User user3 = new ChatUser("User3");
        
        chatRoom.Register(user1);
        chatRoom.Register(user2);
        chatRoom.Register(user3);

        Console.WriteLine();
        user1.Send("Привет всем в этом чате!");

        Console.WriteLine();
        user2.SendPrivate("Как дела?", "User1");

        Console.WriteLine();
        user3.SendPrivate("Привет", "User4");

        Console.WriteLine();
        chatRoom.Unregister(user3);

        Console.WriteLine();
        User user4 = new ChatUser("User4");
        user4.Send("Всем привет, я здесь новенький!");
    }
}