using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blowjob
{
    internal class Door: GameObject, IInteractable
    {
        private bool requiredAccess;
        public bool RequiredAccess { get { return requiredAccess; } }
        public Door(string name, bool requiredAccess) :base(name)
        {
        }
        public string Interact(Player player)
        {
            if (isActive == false) { return "неактивна"; }
            if (requiredAccess == true)
            {
                if (player.HasAccessCard) { return "door opened"; }
                return "access denied";
            }
            return "door opened";
        }
        public override string Info()
        {
            return (id + name + requiredAccess);
        }
    }
}
