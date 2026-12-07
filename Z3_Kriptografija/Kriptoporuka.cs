using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Z3_Kriptografija
{

    enum kriptografija { TEKST, SIFRA }
    enum pomeranje { LEVO, DESNO }

    internal class Kriptoporuka
    {
        string Poruka;
        kriptografija tip = kriptografija.TEKST;

       public Kriptoporuka(string Poruka)
        {
            this.Poruka = Poruka;
        }

        public bool UnesiNoviTekstPoruke(string novaPoruka)
        {
            if (tip.Equals(kriptografija.TEKST))
            {
                Poruka = novaPoruka;
                return true;
            }
            return false;
        }
        public void IspisiPorukuITip()
        {
            Console.WriteLine("Tip poruke : {0} \t Poruke : {1}", tip.ToString(), Poruka);
        }
        public void KriptoDekripto()
        {
            if (tip.Equals(kriptografija.TEKST))
            {
                tip = kriptografija.SIFRA;
                IzvrisiAlgoritam(pomeranje.DESNO);
            }
            else if (tip.Equals(kriptografija.SIFRA))
            {
                tip = kriptografija.TEKST;
                IzvrisiAlgoritam(pomeranje.LEVO);
            }
        }
        void IzvrisiAlgoritam(pomeranje pomeranje)
        {
            char[] porukaChar = Poruka.ToCharArray();
            int velicinaPoruke = porukaChar.Length;
            for (int i = 0; i < velicinaPoruke; i++)
            {
                char elem = porukaChar[i];
                if (char.IsDigit(elem))
                {
                    porukaChar[i] = ZamenaBroja(elem);
                }
                else if (char.IsLetter(elem))
                {
                    porukaChar[i] = ZameniSlova(elem, velicinaPoruke, pomeranje);
                }
                else if (char.IsWhiteSpace(elem))
                {
                    porukaChar[i] = '!';
                }
                Poruka = new string(porukaChar);
            }
        }
        char ZameniSlova(char slovo, int brojKaraktera, pomeranje pomeranje)
        {
            if (char.IsUpper(slovo))
            {
                return PomeriSlovo(slovo, brojKaraktera, pomeranje, 'A', 'Z');
            }
            else if (char.IsLower(slovo))
            {
                return PomeriSlovo(slovo, brojKaraktera, pomeranje, 'a', 'z');
            }
            return slovo;
        }
        char PomeriSlovo(char slovo, int zaKolikoSePomeraKarakter, pomeranje pomeranje, int donjaGranica, int gornjaGranica)
        {
            int brojSlovaAbecede = 26;
            if (pomeranje.Equals(pomeranje.DESNO))
            {
                int pozicijaSlova = zaKolikoSePomeraKarakter + slovo;
                while (pozicijaSlova > gornjaGranica)
                {
                    pozicijaSlova = pozicijaSlova - brojSlovaAbecede;
                }
                return Convert.ToChar(pozicijaSlova);
            }
            else
            {
                int pozicijaSlova = slovo - zaKolikoSePomeraKarakter;
                while (pozicijaSlova < gornjaGranica)
                {
                    pozicijaSlova = pozicijaSlova + brojSlovaAbecede;
                }
                return Convert.ToChar(pozicijaSlova);

            }
        }
        char ZamenaBroja(char broj)
        {
            if (broj != 0)
            {
                int rezultat = 10 - int.Parse(broj.ToString());
                return char.Parse(rezultat.ToString());
            }
            return broj;
        }
    }
}
