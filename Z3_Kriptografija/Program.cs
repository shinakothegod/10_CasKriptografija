using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z3_Kriptografija
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kriptoporuka kp = new Kriptoporuka("Moja 1. poruka se NALAZI bas ovde!!!");
            kp.IspisiPorukuITip();
            kp.KriptoDekripto();
            kp.IspisiPorukuITip();
            kp.KriptoDekripto();
            kp.UnesiNoviTekstPoruke("AB9");
            kp.IspisiPorukuITip();
            kp.KriptoDekripto();
            kp.IspisiPorukuITip();

        }
    }
}
