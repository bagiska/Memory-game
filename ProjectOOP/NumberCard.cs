using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOOP
{
    internal class NumberCard : Card
    {
        private int number;

        public NumberCard(int id, int number) : base(id)
        {
            this.number = number;
        }
        public int GetNumber()
        {
            return number;
        }
        public void SetNumder(int number)
        {
            this.number = number;
        }
        public override string GetCardContent()
        {
            return number.ToString();
        }
    }
}
