using System;
using System.Collections.Generic;
using System.Text;

namespace nazi
{
    class FootballPlayer
    {
        private string _name;
        private string _position;
            private int _age;
            private int _goals;

            public FootballPlayer()
            {
                _name = "نامشخص";
                _position = "نامشخص";
                _‌age = 0;
                _goals = 0;
            }

            public FootballPlayer(string name, string position, int age, int goals = 0)
            {
                _name = name;
                _position = position;
                _age = age;
                _goals = goals;
            }

           
            public string Name
            {
                get { return _name; }
                set
                {
                    _name = value;

                }
            }

            public string Position
            {
                get { return _position; }
                set { _position = value; }
            }

            public int Age
            {
                get { return _age; }
                set
                {
                    _age = value;
                }
            }

            public int Goals
            {
                get { return _goals; }
                set
                {
                    _goals = value;
                }
            }
            public void ScoreGoal()
            {
                Goals++;
                Console.WriteLine($"⚽️ {Name} یک گل زد! مجموع گل‌ها: {Goals}");
            }


            public void Train()
            {
                Console.WriteLine($"{Name} در حال تمرین است 💪");
            }
        }

}

