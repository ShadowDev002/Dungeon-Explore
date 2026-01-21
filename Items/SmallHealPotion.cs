using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    internal class SmallHealPotion
    {
        public string ItemName { get; } = "Small Healing Potion";
        public int HealAmount { get; } = 350;
        public int Price { get; } = 10;
        public int Owned { get; private set; } = 2;

        public void Found(int amount)
        {
            Owned += amount;
        }
        public void Use(Player player) //who is using the potion
        {
            if (Owned > 0 && player.Hp < player.MaxHp)
            {
                player.Heal(HealAmount);
                Console.WriteLine($"You used a {ItemName} and healed for {HealAmount} HP!");
                Owned--;
            }
            else if (Owned == 0)
            {
                Console.WriteLine("No Small Heal Potions left to use!");
            }
            else if (player.Hp > player.MaxHp || player.Hp == player.MaxHp)
            {
                Console.WriteLine("Your health is already on max, cant heal further!");
            }
        }
    }
}
