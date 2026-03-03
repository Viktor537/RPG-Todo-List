using RPGTodoList.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPGTodoList.Models
{
    internal class Quest
    {   
        private static int _counter = 1;
        private int _id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Exp { get; set; }
        public QuestType Type { get; set; }
        public QuestDifficulty Difficulty { get; set; }

        public Quest (int id, string name, string description, int exp, QuestType type, QuestDifficulty difficulty)
        {
            _id = _counter++;
            Name = name;
            Description = description;
            Exp = exp;
            Type = type;
            Difficulty = difficulty;
        }
    }
}
