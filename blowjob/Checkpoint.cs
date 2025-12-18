using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blowjob
{
    internal class Checkpoint: GameObject, IInteractable
    {
        public Checkpoint(string name) : base(name)
        { }
        public string Interact(Player player)
        {
            if (isActive == false) { return "неактивна"; }
            player.LastCheckpointId = id;
            return "новый чекпоинт";
        }
        public override string Info()
        {
            return (id + name);
        }
    }
}
