using System;
using System.Collections.Generic;
using System.Text;

namespace Tydzien_1_Konsola
{
    internal class Produkt
    {
        //String Nadaje sie do tworzenia Nazw
        string nazwa;
        //Double Nadaje sie do liczb po przecinku
        double cena;
        string Kategoria;
        public Produkt(string nazwaProduktu, double cenaProduktu, string kategoriaProduktu)
        {
            nazwa = nazwaProduktu;
            cena = cenaProduktu;
            Kategoria = kategoriaProduktu;
        }
    }
}
