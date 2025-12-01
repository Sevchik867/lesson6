using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson6._2
{
    public abstract class Doctor
    {
        public abstract string Heal();

    }
    public class Hiryrg : Doctor
    {
        public override string Heal()
        {
            return " лечится у хирурга.";
        }
    }
    public class Dantist : Doctor
    {
        public override string Heal()
        {
            return " лечится у дантиста.";
        }
    }
    public class Terapevt : Doctor
    {
        public override string Heal()
        {
            return " лечится у терапевта.";
        }
    }
}
