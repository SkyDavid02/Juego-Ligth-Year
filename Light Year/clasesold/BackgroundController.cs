using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Light_Year
{
    public class BackgroundController
    {
        public Image FondoTierra;
        public Image FondoCielo;
        public Image FondoEspacio;

        public BackgroundController(Image t, Image c, Image e)
        {
            FondoTierra = t;
            FondoCielo = c;
            FondoEspacio = e;
        }

        public Image GetBackground(float height)
        {
            if (height < 300) return FondoTierra;
            if (height < 1000) return FondoCielo;
            return FondoEspacio;
        }
    }
}
