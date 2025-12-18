using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blowjob
{
    internal class Program
    {
        static void Pause()
        {
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void SetActive(bool state)
        {
            Console.Write("Введите Id: ");
            int id = int.Parse(Console.ReadLine());

            GameObject obj = scene.Objects.Find(o => o.Id == id);

            if (obj == null)
            { Console.WriteLine("Объект не найден"); }
            else
            {
                if (state) { obj.Enable(); }
                else { obj.Disable(); }
                Console.WriteLine("Состояние изменено");
            }
            Pause();
        }
        static void InteractWithObject()
        {
            Console.Write("Введите Id: ");
            int id = int.Parse(Console.ReadLine());

            GameObject obj = scene.Objects.Find(o => o.Id == id);

            if (obj is IInteractable interactable)
                Console.WriteLine(interactable.Interact(player));
            else
                Console.WriteLine("Объект не интерактивный");

            Pause();
        }
        static void ShowInteractables()
        {
            foreach (var obj in scene.Objects)
            {
                if (obj is IInteractable)
                    Console.WriteLine(obj.Info());
            }
            Pause();
        }

        static Scene scene = new Scene();
        static Player player = new Player(100);
        static void Main(string[] args)
        {
            scene.Objects.Add(new Door("Door", true));
            scene.Objects.Add(new Checkpoint("cp"));
            scene.Objects.Add(new Trap("trap", 20));

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1 - Показать все объекты");
                Console.WriteLine("2 - Показать интерактивные объекты");
                Console.WriteLine("3 - Взаимодействовать с объектом по Id");
                Console.WriteLine("4 - Отключить объект по Id");
                Console.WriteLine("5 - Включить объект по Id");
                Console.WriteLine("0 - Выход");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        scene.PrintAll();
                        Pause();
                        break;

                    case "2":
                        ShowInteractables();
                        break;

                    case "3":
                        InteractWithObject();
                        break;

                    case "4":
                        SetActive(false);
                        break;

                    case "5":
                        SetActive(true);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный пункт");
                        Pause();
                        break;
                }
            }
        }
    }
}
