using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blowjob
{
    internal class Trap: GameObject, IInteractable
    {
        private int damage;
        public int Damage
        { get { return damage; } }
        public Trap(string name, int damage) :base(name)
        {
            this.damage = damage;
        }
        public string Interact(Player player)
        {
            if (isActive == false) { return "неактивна"; }
            player.Hp -= damage;
            Disable();
            return "ай";
        }
        public override string Info()
        {
            return (id + name);
        }
    }
}
