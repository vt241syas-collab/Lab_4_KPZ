using System;
using System.Collections.Generic;
using System.Linq;

namespace DesignPatterns.Mediator
{
    public interface ICommandCentre
    {
        void RequestLanding(Aircraft aircraft);
        void RequestTakeOff(Aircraft aircraft);
    }

    public class Runway
    {
        public readonly Guid Id = Guid.NewGuid();
        public bool IsBusy { get; private set; }

        private ICommandCentre _commandCentre;

        public Runway(ICommandCentre commandCentre)
        {
            this._commandCentre = commandCentre;
        }

        public void SetBusyStatus(bool isBusy)
        {
            this.IsBusy = isBusy;
            if (this.IsBusy)
                HighLightRed();
            else
                HighLightGreen();
        }

        public void HighLightRed()
        {
            Console.WriteLine($"Злітна смуга {this.Id.ToString().Substring(0, 5)}... зайнята!");
        }

        public void HighLightGreen()
        {
            Console.WriteLine($"Злітна смуга {this.Id.ToString().Substring(0, 5)}... вільна!");
        }
    }

    public class Aircraft
    {
        public string Name;
        public bool IsTakingOff { get; set; }

        private ICommandCentre _commandCentre;

        public Aircraft(string name, int size, ICommandCentre commandCentre)
        {
            this.Name = name;
            this._commandCentre = commandCentre;
        }

        public void Land()
        {
            Console.WriteLine($"Літак {this.Name} запитує посадку.");
            _commandCentre.RequestLanding(this);
        }

        public void TakeOff()
        {
            Console.WriteLine($"Літак {this.Name} запитує зліт.");
            this.IsTakingOff = true;
            _commandCentre.RequestTakeOff(this);
            this.IsTakingOff = false;
        }
    }

    public class CommandCentre : ICommandCentre
    {
        private List<Runway> _runways = new List<Runway>();
        private List<Aircraft> _aircrafts = new List<Aircraft>();

        private Dictionary<Aircraft, Runway> _aircraftRunwayMap = new Dictionary<Aircraft, Runway>();

        public void RegisterRunway(Runway runway)
        {
            _runways.Add(runway);
        }

        public void RegisterAircraft(Aircraft aircraft)
        {
            _aircrafts.Add(aircraft);
        }

        public void RequestLanding(Aircraft aircraft)
        {
            Console.WriteLine("Командний центр: Перевірка вільних злітних смуг...");
            var freeRunway = _runways.FirstOrDefault(r => !r.IsBusy);

            if (freeRunway != null)
            {
                freeRunway.SetBusyStatus(true);
                _aircraftRunwayMap[aircraft] = freeRunway;
                Console.WriteLine($"Командний центр: Літак {aircraft.Name} успішно приземлився.\n");
            }
            else
            {
                Console.WriteLine($"Командний центр: Неможливо посадити {aircraft.Name}, всі смуги зайняті.\n");
            }
        }

        public void RequestTakeOff(Aircraft aircraft)
        {
            if (_aircraftRunwayMap.ContainsKey(aircraft))
            {
                var runway = _aircraftRunwayMap[aircraft];
                runway.SetBusyStatus(false);
                _aircraftRunwayMap.Remove(aircraft);
                Console.WriteLine($"Командний центр: Літак {aircraft.Name} успішно злетів.\n");
            }
            else
            {
                Console.WriteLine($"Командний центр: Літак {aircraft.Name} зараз не знаходиться на жодній смузі.\n");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CommandCentre commandCentre = new CommandCentre();

            Runway runway1 = new Runway(commandCentre);
            Runway runway2 = new Runway(commandCentre);
            commandCentre.RegisterRunway(runway1);
            commandCentre.RegisterRunway(runway2);

            Aircraft boeing = new Aircraft("Boeing-747", 100, commandCentre);
            Aircraft airbus = new Aircraft("Airbus-A320", 80, commandCentre);
            Aircraft an225 = new Aircraft("Antonov-225 Mriya", 250, commandCentre);

            commandCentre.RegisterAircraft(boeing);
            commandCentre.RegisterAircraft(airbus);
            commandCentre.RegisterAircraft(an225);

            Console.WriteLine("=== Симуляція аеропорту ===\n");

            boeing.Land();
            airbus.Land();
            an225.Land();

            boeing.TakeOff();
            an225.Land();
        }
    }
}