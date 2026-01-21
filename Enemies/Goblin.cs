using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{   
    internal class Goblin : Enemy
    {
        public Goblin()
        {
            Name = "Goblin";
            Hp = 250;
            MaxHp = 250;
            Atk = 50;
        }
    }
}
