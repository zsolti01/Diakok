using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diakok
{
    public class Nev
    {
        public string keresztnev { get; set; }
        public string vezeteknev { get; set; }
        public Nev(string keresztnev, string vezeteknev)
        {
            this.keresztnev = keresztnev;
            this.vezeteknev = vezeteknev;
        }
    }

    public class Diak
    {
        public Nev név { get; set; }
        public String telefonszám { get; set; }
        public String emailcím { get; set; }
        public int zsebpénz { get; set; }
        public String telefonTípus { get; set; }

        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }
    }
}
