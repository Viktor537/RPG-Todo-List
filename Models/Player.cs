using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGTodoList.Models
{
    internal class Player
    {
        public string Name { get; set; }
        public int Xp { get; set; }
        public int Level { get; set; }
        public string Class { get; set; }

        public Player(string name, string playerClass)
        {
            Name = name;
            Class = playerClass;

            if (Name == null)
            {
                Console.WriteLine("Въведете име.");
                return;
            } 

            if (Class == null)
            {
                Console.WriteLine("Въведете клас.");
                return;
            }

            if (Xp < 0)
            {
                Console.WriteLine("XP не може да е отрицателно число");
                Xp = 0; 
            }

            if (Level <= 0)
            {
                Console.WriteLine("Нивото не може да е отрицателно число или 0.");
                Level = 1;
            }
        }

    }
}
