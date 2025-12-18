using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blowjob
{
    internal abstract class GameObject
    {
        protected int id;
        protected string name;
        public int Id
        {
            get
            {
                return id;
            }
        }
        public string Name
        {
            get
            {
                return name;
            }
        }
        public bool isActive { get; private set; }

        public GameObject(string name)
        {
            id = CountId.Idid();
            this.name = name;
        }
        public void Enable()
        {
            if (isActive) { Console.WriteLine("GameObject уже активен"); }
            isActive = true;
        }
        public void Disable()
        {
            if (isActive == false) { Console.WriteLine("GameObject и так неактивен"); }
            isActive = false;
        }
        public abstract string Info();
    }
}
