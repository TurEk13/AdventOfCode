using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Zadania._2026;

public class D01Z01 : IZadanie
{
    private UInt64 _Wynik;
    private Dictionary<UInt32, UInt32> _Produkty;

    public D01Z01(bool daneTestowe = false)
    {
        this._Produkty = [];

        StreamReader sr = new(new FileStream(daneTestowe ? ".\\Dane\\2026\\01\\proba.txt" : ".\\Dane\\2026\\01\\dane.txt", FileMode.Open, FileAccess.Read));

        while(UInt32.TryParse(sr.ReadLine(), out UInt32 id))
        {
            if(!this._Produkty.TryAdd(id, 1))
            {
                this._Produkty[id]++;
            }
        }

        sr.Close();
    }

    public void RozwiazanieZadania()
    {
        uint[] najwieksze = [.. this._Produkty.OrderByDescending(p => p.Value).ToDictionary().Keys.Take(3)];

        this._Wynik = najwieksze[0] * najwieksze[1] * najwieksze[2];
    }

    public string PokazRozwiazanie()
    {
        return this._Wynik.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }
}