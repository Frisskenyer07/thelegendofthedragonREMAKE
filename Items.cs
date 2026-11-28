using System;
using System.Collections.Generic;
using System.Text;

namespace tlotdREMAKEEEEEEE
{
    internal class Items
    {
        public Items(int id, string name, int price, int damage, int heal)
        {
            Id = id;
            Name = name;
            Price = price;
            Damage = damage;
            Heal = heal;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public int Damage { get; set; }
        public int Heal { get; set; }
    }
}
