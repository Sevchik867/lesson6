namespace lesson6._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Phone phone1 = new Phone("+3758452751", "iphone8", "1.1");
            Phone phone2 = new Phone("+3759473576", "iphone10", "1.0");
            Phone phone3 = new Phone("+3757452645", "iphone11", "1.05");

            phone1.receiveCall("Sasha");
            Console.WriteLine(phone1.getNumber());
            phone2.receiveCall("Anna");
            Console.WriteLine(phone2.getNumber());
            phone3.receiveCall("Stas");
            Console.WriteLine(phone3.getNumber());
            phone1.receiveCall("Nastya", phone1.getNumber());

            phone1.sendMessage("+3751234567", "+3758455134", "+3756357367");
        }
    }
}
