using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blowjob
{
    internal class Scene
    {
        public List<GameObject> Objects { get; } = new List<GameObject>();

        public void PrintAll()
        {
            if (Objects != null)
            {
                foreach (var obj in Objects)
                {
                    obj.Info();
                }
            }
            else { Console.WriteLine("Нет обьектов"); }
        }
    }
}
