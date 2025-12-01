using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson6._1
{
    public class Phone
    {
        private string number { get; set; }
        private string model {get; set;}
        private string weight {  get; set; }
        public Phone(string number, string model, string weight)
        {
            this.number = number;
            this.model = model;
            this.weight = weight;
        }
        public Phone(string number, string model)
        {
            this.number=number;
            this.model = model;
            this.weight = "default";
        }
        public Phone() { }
        public string getNumber()
        {
            return number;
        }
        public void receiveCall(string name)
        {
            Console.WriteLine("Звонит " + name);
        }
        public void receiveCall(string name, string number)
        {
            Console.WriteLine("Звонит " + name + " "+ number);
        }
        public void sendMessage(params string[] numbers)
        {
            Console.WriteLine("Сообщения отправлены на номера:");
            foreach (var n in numbers)
            {
                Console.WriteLine(n);
            }
        }
    }
}
