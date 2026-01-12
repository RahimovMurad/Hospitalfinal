using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Models
{
    public class Departament
    {
        public string Name { get; set; }

        public static List<Departament> Departaments = new List<Departament>()
        {
            new Departament() { Name = "Pediatriya" },
            new Departament() { Name = "Travmatologiya" },
            new Departament() { Name = "Stamotologiya" }
        };
        public Departament()
        {
        }

        public Departament(string name)
        {
            Name = name;
        }


    }
}