using System;
using System.Collections.Generic;

namespace PatternsHomework
{
    public interface ICommand
    {
        void Execute();
        void Undo();
        bool Done { get; }
    }

    public class Light
    {
        public bool IsOn { get; private set; }
        public void On() => IsOn = true;
        public void Off() => IsOn = false;
    }

    public class Door
    {
        public bool IsOpen { get; private set; }
        public void Open() => IsOpen = true;
        public void Close() => IsOpen = false;
    }

    public class Thermostat
    {
        public int Temp { get; private set; }
        public Thermostat(int t) => Temp = t;
        public void Up() => Temp++;
        public void Down() => Temp--;
    }

    public class TV
    {
        public bool OnOff { get; private set; }
        public void Toggle() => OnOff = !OnOff;
    }

    public abstract class BaseCommand : ICommand
    {
        public bool Done { get; protected set; }
        public abstract void Execute();
        public abstract void Undo();
    }

    public class LightOnCommand : BaseCommand
    {
        Light light;
        public LightOnCommand(Light l) => light = l;
        public override void Execute() { light.On(); Done = true; }
        public override void Undo() { if (!Done) throw new Exception("Команда не выполнялась"); light.Off(); Done = false; }
    }

    public class LightOffCommand : BaseCommand
    {
        Light light;
        public LightOffCommand(Light l) => light = l;
        public override void Execute() { light.Off(); Done = true; }
        public override void Undo() { if (!Done) throw new Exception("Команда не выполнялась"); light.On(); Done = false; }
    }

    public class DoorOpenCommand : BaseCommand
    {
        Door door;
        public DoorOpenCommand(Door d) => door = d;
        public override void Execute() { door.Open(); Done = true; }
        public override void Undo() { if (!Done) throw new Exception("Команда не выполнялась"); door.Close(); Done = false; }
    }

    public class DoorCloseCommand : BaseCommand
    {
        Door door;
        public DoorCloseCommand(Door d) => door = d;
        public override void Execute() { door.Close(); Done = true; }
        public override void Undo() { if (!Done) throw new Exception("Команда не выполнялась"); door.Open(); Done = false; }
    }

    public class TempUpCommand : BaseCommand
    {
        Thermostat t;
        public TempUpCommand(Thermostat th) => t = th;
        public override void Execute() { t.Up(); Done = true; }
        public override void Undo() { if (!Done) throw new Exception("Команда не выполнялась"); t.Down(); Done = false; }
    }

    public class TempDownCommand : BaseCommand
    {
        Thermostat t;
        public TempDownCommand(Thermostat th) => t = th;
        public override void Execute() { t.Down(); Done = true; }
        public override void Undo() { if (!Done) throw new Exception("Команда не выполнялась"); t.Up(); Done = false; }
    }

    public class TVToggleCommand : BaseCommand
    {
        TV tv;
        public TVToggleCommand(TV t) => tv = t;
        public override void Execute() { tv.Toggle(); Done = true; }
        public override void Undo() { if (!Done) throw new Exception("Команда не выполнялась"); tv.Toggle(); Done = false; }
    }

    public class Invoker
    {
        Stack<ICommand> history = new Stack<ICommand>();

        public void Run(ICommand cmd)
        {
            cmd.Execute();
            if (cmd.Done) history.Push(cmd);
        }

        public void Undo()
        {
            if (history.Count == 0) throw new Exception("История пуста");
            var last = history.Pop();
            last.Undo();
        }

        public void UndoMany(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (history.Count == 0) throw new Exception("Больше нечего отменять");
                var cmd = history.Pop();
                cmd.Undo();
            }
        }
    }

  
    public abstract class Beverage
    {
        public void MakeDrink()
        {
            BoilWater();
            Brew();
            PourInCup();
            if (AddCondimentsAnswer()) AddCondiments();
        }

        protected void BoilWater() => Console.WriteLine("Кипятим воду");
        protected abstract void Brew();
        protected void PourInCup() => Console.WriteLine("Наливаем в кружку");
        protected abstract void AddCondiments();
        protected virtual bool AddCondimentsAnswer() => true;
    }

    public class Tea : Beverage
    {
        bool withLemon;
        public Tea(bool lemon = true) => withLemon = lemon;
        protected override void Brew() => Console.WriteLine("Завариваем чай");
        protected override void AddCondiments() => Console.WriteLine("Добавляем лимон");
        protected override bool AddCondimentsAnswer() => withLemon;
    }

    public class Coffee : Beverage
    {
        bool withMilk;
        public Coffee(bool milk = true) => withMilk = milk;
        protected override void Brew() => Console.WriteLine("Варим кофе");
        protected override void AddCondiments() => Console.WriteLine("Добавляем молоко и сахар");
        protected override bool AddCondimentsAnswer() => withMilk;
    }

    public class HotChocolate : Beverage
    {
        bool marsh;
        public HotChocolate(bool m = true) => marsh = m;
        protected override void Brew() => Console.WriteLine("Смешиваем какао с молоком");
        protected override void AddCondiments() => Console.WriteLine(marsh ? "Добавляем маршмеллоу" : "Без маршмеллоу");
        protected override bool AddCondimentsAnswer() => marsh;
    }

    public interface IMediator
    {
        void Send(string from, string message);
        void SendPrivate(string from, string to, string message);
        void Register(User u);
        void Unregister(User u);
    }

    public class ChatRoom : IMediator
    {
        Dictionary<string, User> users = new Dictionary<string, User>();

        public void Register(User u)
        {
            if (users.ContainsKey(u.Name)) throw new Exception("Пользователь уже есть");
            users[u.Name] = u;
            foreach (var us in users.Values) us.SystemMsg($"{u.Name} вошёл в чат");
        }

        public void Unregister(User u)
        {
            if (!users.Remove(u.Name)) throw new Exception("Такого юзера нет");
            foreach (var us in users.Values) us.SystemMsg($"{u.Name} покинул чат");
        }

        public void Send(string from, string msg)
        {
            if (!users.ContainsKey(from)) throw new Exception("Ты не в чате");
            foreach (var u in users.Values)
                if (u.Name != from)
                    u.Receive(from, msg);
        }

        public void SendPrivate(string from, string to, string msg)
        {
            if (!users.ContainsKey(from) || !users.ContainsKey(to))
                throw new Exception("Ошибка в именах пользователей");
            users[to].PrivateMsg(from, msg);
        }
    }

    public class User
    {
        public string Name { get; }
        IMediator mediator;
        public User(string name) => Name = name;

        public void Join(IMediator m)
        {
            mediator = m;
            mediator.Register(this);
        }

        public void Leave()
        {
            mediator.Unregister(this);
            mediator = null;
        }

        public void Send(string msg)
        {
            if (mediator == null) throw new Exception("Ты не в чате");
            mediator.Send(Name, msg);
        }

        public void SendPrivate(string to, string msg)
        {
            if (mediator == null) throw new Exception("Ты не в чате");
            mediator.SendPrivate(Name, to, msg);
        }

        public void Receive(string from, string msg)
        {
            Console.WriteLine($"{Name} получил от {from}: {msg}");
        }

        public void PrivateMsg(string from, string msg)
        {
            Console.WriteLine($"{Name} ЛИЧНОЕ от {from}: {msg}");
        }

        public void SystemMsg(string msg)
        {
            Console.WriteLine($"{Name} [СИСТЕМА]: {msg}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Команда ===");
            var light = new Light();
            var door = new Door();
            var term = new Thermostat(22);
            var tv = new TV();
            var inv = new Invoker();

            inv.Run(new LightOnCommand(light));
            Console.WriteLine($"Свет включен: {light.IsOn}");
            inv.Run(new DoorOpenCommand(door));
            Console.WriteLine($"Дверь открыта: {door.IsOpen}");
            inv.Run(new TempUpCommand(term));
            Console.WriteLine($"Температура: {term.Temp}");
            inv.Run(new TVToggleCommand(tv));
            Console.WriteLine($"ТВ включен: {tv.OnOff}");

            Console.WriteLine("Отменяем 2 последних команды:");
            inv.UndoMany(2);
            Console.WriteLine($"Температура: {term.Temp}, ТВ включен: {tv.OnOff}");

            Console.WriteLine("\n=== Шаблонный метод ===");
            var tea = new Tea();
            tea.MakeDrink();
            Console.WriteLine();
            var coffee = new Coffee(false);
            coffee.MakeDrink();
            Console.WriteLine();
            var choco = new HotChocolate();
            choco.MakeDrink();

            Console.WriteLine("\n=== Посредник ===");
            var chat = new ChatRoom();
            var a = new User("Аскар");
            var b = new User("Тимур");
            var c = new User("Руслан");

            a.Join(chat);
            b.Join(chat);
            c.Join(chat);

            a.Send("Привет всем!");
            b.SendPrivate("Аскар", "Здарова, Аскар!");
            c.Leave();

            try
            {
                c.Send("Я ушла, но пишу :)");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }
    }
}
