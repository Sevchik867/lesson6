namespace Lesson6._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlanHeal plan1 = new PlanHeal(1);
            PlanHeal plan2 = new PlanHeal(2);
            PlanHeal plan3 = new PlanHeal(3);
            Patient patientSasha = new Patient("Саша", plan3 );
            patientSasha.choiceHeal();
            Patient patientAnna = new Patient("Аня", plan2);
            patientAnna.choiceHeal();
        }
    }
}
