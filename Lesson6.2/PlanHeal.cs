using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson6._2
{
    public class PlanHeal
    {
        private int code {  get; set; }

        public PlanHeal(int code)
        {
            this.code = code;
        }
        public int getCode()
        {
            return code;
        }

    }
}
