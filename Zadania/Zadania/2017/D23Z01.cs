using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Zadania._2017;

public partial class D23Z01 : IZadanie
{
    private int _Wynik;
    private readonly List<Komenda> _ListaKomend;
    private Dictionary<char, int> _Rejestry;

    [GeneratedRegex(@"(?'komenda'\w{3}) (?'rejestr'(\w|\d){1}) (?'wartosc'([-]?\d{1,10})|\w{1})")]
    private static partial Regex WzorKomenda { get; }
    public D23Z01(bool daneTestowe = false)
    {
        Regex komenda = WzorKomenda;
        this._Wynik = 0;
        this._ListaKomend = [];

        this._Rejestry = [];
        this._Rejestry.Add('a', 0);
        this._Rejestry.Add('b', 0);
        this._Rejestry.Add('c', 0);
        this._Rejestry.Add('d', 0);
        this._Rejestry.Add('e', 0);
        this._Rejestry.Add('f', 0);
        this._Rejestry.Add('g', 0);
        this._Rejestry.Add('h', 0);

        StreamReader sr = new StreamReader(new FileStream(daneTestowe ? ".\\Dane\\2017\\23\\proba.txt" : ".\\Dane\\2017\\23\\dane.txt", FileMode.Open, FileAccess.Read));

        MatchCollection mc = WzorKomenda.Matches(sr.ReadToEnd());

        foreach(Match m in mc)
        {
            Wartosc rejestr;
            Wartosc wartosc;
            int tmp;

            switch(Int32.TryParse(m.Groups["rejestr"].Value, out tmp))
            {
                case true:
                    rejestr = new Wartosc(tmp, null);
                    break;
                case false:
                    rejestr = new Wartosc(null, m.Groups["rejestr"].Value[0]);
                    break;
            }

            switch (Int32.TryParse(m.Groups["wartosc"].Value, out tmp))
            {
                case true:
                    wartosc = new Wartosc(tmp, null);
                    break;
                case false:
                    wartosc = new Wartosc(null, m.Groups["wartosc"].Value[0]);
                    break;
            }

            this._ListaKomend.Add(new Komenda(m.Groups["komenda"].Value, rejestr, wartosc));
        }

        sr.Close();
    }

    public void RozwiazanieZadania()
    {
        int obecnaInstrukcja = 0;

        while(obecnaInstrukcja >= 0 && obecnaInstrukcja < this._ListaKomend.Count)
        {
            switch (this._ListaKomend[obecnaInstrukcja].Instrukcja)
            {
                case "set":
                    if (this._ListaKomend[obecnaInstrukcja].Wartosc.wartosc is not null)
                    {
                        this._Rejestry[this._ListaKomend[obecnaInstrukcja].Rejestr.rejestr.Value] = this._ListaKomend[obecnaInstrukcja].Wartosc.wartosc.Value;
                        break;
                    }
                    this._Rejestry[this._ListaKomend[obecnaInstrukcja].Rejestr.rejestr.Value] = this._Rejestry[this._ListaKomend[obecnaInstrukcja].Wartosc.rejestr.Value];
                    break;
                case "sub":
                    if (this._ListaKomend[obecnaInstrukcja].Wartosc.wartosc is not null)
                    {
                        this._Rejestry[this._ListaKomend[obecnaInstrukcja].Rejestr.rejestr.Value] -= this._ListaKomend[obecnaInstrukcja].Wartosc.wartosc.Value;
                        break;
                    }
                    this._Rejestry[this._ListaKomend[obecnaInstrukcja].Rejestr.rejestr.Value] -= this._Rejestry[this._ListaKomend[obecnaInstrukcja].Wartosc.rejestr.Value];
                    break;
                case "mul":
                    this._Wynik++;
                    if (this._ListaKomend[obecnaInstrukcja].Wartosc.wartosc is not null)
                    {
                        this._Rejestry[this._ListaKomend[obecnaInstrukcja].Rejestr.rejestr.Value] *= this._ListaKomend[obecnaInstrukcja].Wartosc.wartosc.Value;
                        break;
                    }
                    this._Rejestry[this._ListaKomend[obecnaInstrukcja].Rejestr.rejestr.Value] *= this._Rejestry[this._ListaKomend[obecnaInstrukcja].Wartosc.rejestr.Value];
                    break;
                case "jnz":
                    if (this._ListaKomend[obecnaInstrukcja].Rejestr.rejestr is not null)
                    {
                        if (this._Rejestry[this._ListaKomend[obecnaInstrukcja].Rejestr.rejestr.Value] != 0)
                        {
                            obecnaInstrukcja += this._ListaKomend[obecnaInstrukcja].Wartosc.wartosc.Value;
                            continue;
                        }
                        break;
                    }

                    if (this._ListaKomend[obecnaInstrukcja].Rejestr.wartosc is not null)
                    {
                        if (this._ListaKomend[obecnaInstrukcja].Rejestr.wartosc != 0)
                        {
                            obecnaInstrukcja += this._ListaKomend[obecnaInstrukcja].Wartosc.wartosc.Value;
                            continue;
                        }
                        break;
                    }

                    break;
            }
            obecnaInstrukcja++;
        }
    }

    public string PokazRozwiazanie()
    {
        return this._Wynik.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }

    private record Wartosc(int? wartosc, char? rejestr);

    private record Komenda(string Instrukcja, Wartosc Rejestr, Wartosc Wartosc);
}