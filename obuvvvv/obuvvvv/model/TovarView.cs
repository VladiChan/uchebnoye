using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace obuvvvv.model
{
    class TovarView
    {
        public TovarView(Tovar tovar, bool chvet)
        {
            this.tovar = tovar;
            this.chvet = chvet;

        }
        public Tovar tovar { get; set; }
        public bool chvet { get; set; }
    }
}
