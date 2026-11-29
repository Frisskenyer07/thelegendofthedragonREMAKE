using System;
using System.Collections.Generic;
using System.Text;

namespace tlotdREMAKEEEEEEE
{
    internal class Mobok
    {
        public Mobok(string name, int health, int damage, int penzamitadhamegolod, int lvl, int xpittvanmar)
        {
            Health = health;
            Name = name;
            Damage = damage;
            Penzamitadhamegolod = penzamitadhamegolod;
            LVL = lvl;
            Xpittvanmar = xpittvanmar;
        }

        public int Health { get; set; }
        public string Name { get; set; }
        public int Damage { get; set; }
        public int Penzamitadhamegolod { get; set; }
        public int LVL { get; set; }
        public int Xpittvanmar { get; set; }
    }
}
