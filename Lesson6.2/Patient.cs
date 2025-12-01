using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson6._2
{
    class Patient
    {
        private string name {  get; set; }
        private PlanHeal planHeal { get; set; }
        public Patient(string name, PlanHeal planHeal)
        {
            this.name = name;
            this.planHeal = planHeal;
        }
        public void choiceHeal()
        {
            Doctor doctor;
            if (planHeal.getCode() == 1) { doctor = new Hiryrg(); Console.WriteLine(name + doctor.Heal()); }
            if (planHeal.getCode() == 2) { doctor = new Dantist(); Console.WriteLine(name + doctor.Heal()); }
            else { doctor = new Terapevt(); Console.WriteLine(name + doctor.Heal()); }
        }
    }
}
