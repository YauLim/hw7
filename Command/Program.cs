public interface ICommand
{
    void Execute();
    void Undo();
}

public class Light
{
    public void TurnOn() => Console.WriteLine("Свет включен");
    public void TurnOff() => Console.WriteLine("Свет выключен");
}

public class Door
{
    public void Open() => Console.WriteLine("Дверь открыта");
    public void Close() => Console.WriteLine("Дверь закрыта");
}

public class Thermostat
{
    private int temperature = 20;
    public void IncreaseTemperature() => Console.WriteLine($"Температура увеличена до {++temperature}°C");
    public void DecreaseTemperature() => Console.WriteLine($"Температура уменьшена до {--temperature}°C");
    public int GetTemperature() => temperature;
}

public class Television
{
    public void TurnOn() => Console.WriteLine("Телевизор включен");
    public void TurnOff() => Console.WriteLine("Телевизор выключен");
}

public class LightOnCommand : ICommand
{
    private Light light;
    public LightOnCommand(Light light) => this.light = light;
    public void Execute() => light.TurnOn();
    public void Undo() => light.TurnOff();
}

public class LightOffCommand : ICommand
{
    private Light light;
    public LightOffCommand(Light light) => this.light = light;
    public void Execute() => light.TurnOff();
    public void Undo() => light.TurnOn();
}

public class DoorOpenCommand : ICommand
{
    private Door door;
    public DoorOpenCommand(Door door) => this.door = door;
    public void Execute() => door.Open();
    public void Undo() => door.Close();
}

public class DoorCloseCommand : ICommand
{
    private Door door;
    public DoorCloseCommand(Door door) => this.door = door;
    public void Execute() => door.Close();
    public void Undo() => door.Open();
}

public class ThermostatIncreaseCommand : ICommand
{
    private Thermostat thermostat;
    public ThermostatIncreaseCommand(Thermostat thermostat) => this.thermostat = thermostat;
    public void Execute() => thermostat.IncreaseTemperature();
    public void Undo() => thermostat.DecreaseTemperature();
}

public class ThermostatDecreaseCommand : ICommand
{
    private Thermostat thermostat;
    public ThermostatDecreaseCommand(Thermostat thermostat) => this.thermostat = thermostat;
    public void Execute() => thermostat.DecreaseTemperature();
    public void Undo() => thermostat.IncreaseTemperature();
}

public class TelevisionOnCommand : ICommand
{
    private Television tv;
    public TelevisionOnCommand(Television tv) => this.tv = tv;
    public void Execute() => tv.TurnOn();
    public void Undo() => tv.TurnOff();
}

//Класс Invoker
public class SmartHomeController
{
    private Stack<ICommand> commandHistory = new Stack<ICommand>();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        commandHistory.Push(command);
    }

    public void UndoLastCommand()
    {
        if (commandHistory.Count == 0)
        {
            Console.WriteLine("Ошибка: Нет команд для отмены");
            return;
        }
        ICommand command = commandHistory.Pop();
        command.Undo();
    }
}

class Program
{
    static void Main()
    {
        Light light = new Light();
        Door door = new Door();
        Thermostat thermostat = new Thermostat();
        Television tv = new Television();

        ICommand lightOn = new LightOnCommand(light);
        ICommand lightOff = new LightOffCommand(light);
        ICommand doorOpen = new DoorOpenCommand(door);
        ICommand doorClose = new DoorCloseCommand(door);
        ICommand tempUp = new ThermostatIncreaseCommand(thermostat);
        ICommand tempDown = new ThermostatDecreaseCommand(thermostat);
        ICommand tvOn = new TelevisionOnCommand(tv);

        SmartHomeController controller = new SmartHomeController();

        controller.ExecuteCommand(lightOn);
        controller.ExecuteCommand(doorOpen);
        controller.ExecuteCommand(tempUp);
        controller.ExecuteCommand(tempUp);
        controller.ExecuteCommand(tvOn);

        controller.UndoLastCommand(); 
        controller.UndoLastCommand(); 
        controller.UndoLastCommand(); 
        controller.UndoLastCommand(); 
        controller.UndoLastCommand(); 
    }
}