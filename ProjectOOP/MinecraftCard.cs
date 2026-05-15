using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOOP
{
    internal class MinecraftCard : Card
    {                                   
        private string imageName;
        public MinecraftCard(int id, string imageName) : base(id)
        {                                                         
            this.imageName = imageName;
        }
        public string GetImageName()
        {
            return imageName;
        }
        public void SetImageName(string imageName)
        {
            this.imageName = imageName;
        }
        public override string GetCardContent()
        {
            return imageName;
        }
    }
}
