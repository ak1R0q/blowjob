using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blowjob
{
    internal class Player: IDamageable
    {
        public int Hp { get; set; }
        public bool HasAccessCard { get; set; }
        public int LastCheckpointId { get; set; }

        public Player(int hp)
        {
            this.Hp = hp;
            this.HasAccessCard = false;
            this.LastCheckpointId = 0;
        }
        public void ApplyDamage(int amount)
        {
            Hp -= amount;
        }
    }
}
