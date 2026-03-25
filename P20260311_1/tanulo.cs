using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P20260311_1
{
    public class tanulo
    {
        static int idCount = 0;
        int id;
        string nev;
        string agazat;
        DateTime szulDatum;

        public tanulo(string nev, string agazat, DateTime szuDate)
        {
            id = idCount++;
            this.nev = nev;
            this.agazat = agazat;
            this.szulDatum = szuDate;
        }

        public int Id { get => Id; set => Id = value; }
        public string Nev { get => nev; set => nev = value; }
        public string Agazat { get => agazat; set => agazat = value; }
 
        public DateTime SzulDatum { get => szulDatum; set => szulDatum = value; }
    }
}
