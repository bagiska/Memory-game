using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOOP
{
    internal class Card
    {
        private int ID; 
        private bool isMatched;
        private bool isFlipped; 

        public Card(int ID) 
        {                   
            this.ID = ID;
            isMatched = false;
            isFlipped = false;
        }
        public int getID()
        {
            return ID;
        }
        public bool getIsMatched()
        {
            return isMatched;
        }
        public bool getIsFlipped()
        {
            return isFlipped;
        }
        public void setIsMatched(bool value)
        {
            isMatched = value;
        }
        public void setIsFlipped(bool value)
        {
            isFlipped = value;
        }
        public virtual string GetCardContent()
        {                                    
            return "";
        }
    }
}
