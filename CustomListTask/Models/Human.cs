using System;
using CustomListTask.Exceptions;

namespace CustomListTask.Models
{
    public class Human
    {
        public string Name;
        public string Surname;
        public int Age;

        public Human(string name, string surname, int age)
        {
            if (age <= 0)
            {
                throw new AgeException("Age must be greater than zero");
            }

            Name = name;
            Surname = surname;
            Age = age;
        }
    }
}
