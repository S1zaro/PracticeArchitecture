using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public interface IDomainObject
    {
        int Id { get; set; }
    }
    public class Figure : IDomainObject
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Universe { get; set; }
        public string Series { get; set; }
        public string Character { get; set; }
        public decimal Price { get; set; }




        public Figure()
        {

        }
       
        public Figure(string name, string universe, string series, string character, decimal price)
        {
            Name = name;
            Universe = universe;
            Series = series;
            Character = character;
            Price = price;
        }
    }
}
