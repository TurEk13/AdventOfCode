using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Zadania._2017;

public class D21Z02 : IZadanie
{
    private int _Wynik;
    private readonly List<Regula> _ListaZmian;
    private List<string> _ObecnaWersja;

    public D21Z02(bool daneTestowe = false)
    {
        this._Wynik = 0;
        string[] tmp = new string[2];
        this._ObecnaWersja = [.. ".#./..#/###".Split('/')];

        StreamReader sr = new StreamReader(new FileStream(daneTestowe ? ".\\bin\\Debug\\net11.0-windows\\Dane\\2017\\21\\proba.txt" : ".\\bin\\Debug\\net11.0-windows\\Dane\\2017\\21\\dane.txt", FileMode.Open, FileAccess.Read));

        this._ListaZmian = [.. sr.ReadToEnd().Split("\r\n").Select(lz =>
        {
            tmp = lz.Split(" => ");
            return new Regula(tmp[0], tmp[1]);
        })];

        sr.Close();
    }

    public void RozwiazanieZadania()
    {
        int maks = 18;

        for(int i = 0; i < maks; i++)
        {
            switch(this._ObecnaWersja[0].Length % 2)
            {
                case 0:
                    this.NowaMapa(2);
                    break;
                default:
                    this.NowaMapa(3);
                    break;
            }
        }

        this._Wynik = this._ObecnaWersja.Sum(wiersz => wiersz.Count(znak => znak.Equals('#')));
    }

    private void NowaMapa(int dlugosc)
    {
        List<string> wynik = [], tmp;
        string tmpRozlozone, tmpNowe;
        int runda;

        for(int wysokosc = 0; wysokosc < this._ObecnaWersja.Count; wysokosc += dlugosc)
        {
            for(int i = 0; i < dlugosc + 1; i++)
            {
                wynik.Add(string.Empty);
            }

            for(int szerokosc = 0; szerokosc < this._ObecnaWersja.Count; szerokosc += dlugosc)
            {
                tmpRozlozone = string.Join("/", this.PobierzFragment(szerokosc, wysokosc, dlugosc));
                tmpNowe = this._ListaZmian.FirstOrDefault(lz => lz.Wzor.Equals(tmpRozlozone))?.Zamiana;
                runda = 1;
                
                while(tmpNowe is null && runda < 8)
                {
                    tmpNowe = this.Obroc(runda, tmpRozlozone, dlugosc);
                    tmpNowe = this._ListaZmian.FirstOrDefault(lz => lz.Wzor.Equals(tmpNowe))?.Zamiana;
                    runda++;
                }
                
                tmp = [.. tmpNowe.Split("/")];

                for(int i = 0; i < tmp.Count; i++)
                {
                    wynik[wynik.Count - tmp.Count + i] += tmp[i];
                }
            }
        }

        this._ObecnaWersja = wynik;
    }

    private string Obroc(int runda, string obroc, int dlugosc) => (dlugosc, runda) switch
    {
        (2, 1) => new string([obroc[3], obroc[4], '/', obroc[0], obroc[1]]),
        (2, 2) => new string([obroc[1], obroc[0], '/', obroc[4], obroc[3]]),
        (2, 3) => new string([obroc[4], obroc[3], '/', obroc[1], obroc[0]]),

        (2, 4) => new string([obroc[3], obroc[0], '/', obroc[4], obroc[1]]),
        (2, 5) => new string([obroc[0], obroc[3], '/', obroc[1], obroc[4]]),
        (2, 6) => new string([obroc[4], obroc[1], '/', obroc[3], obroc[0]]),
        (2, 7) => new string([obroc[1], obroc[4], '/', obroc[3], obroc[0]]),

        (3, 1) => new string([obroc[8], obroc[9], obroc[10], '/', obroc[4], obroc[5], obroc[6], '/', obroc[0], obroc[1], obroc[2]]),
        (3, 2) => new string([obroc[2], obroc[1], obroc[0], '/', obroc[6], obroc[5], obroc[4], '/', obroc[10], obroc[9], obroc[8]]),
        (3, 3) => new string([obroc[10], obroc[9], obroc[8], '/', obroc[6], obroc[5], obroc[4], '/', obroc[2], obroc[1], obroc[0]]),

        (3, 4) => new string([obroc[0], obroc[4], obroc[8], '/', obroc[1], obroc[5], obroc[9], '/', obroc[2], obroc[6], obroc[10]]),
        (3, 5) => new string([obroc[8], obroc[4], obroc[0], '/', obroc[9], obroc[5], obroc[1], '/', obroc[10], obroc[6], obroc[2]]),
        (3, 6) => new string([obroc[10], obroc[6], obroc[2], '/', obroc[9], obroc[5], obroc[1], '/', obroc[8], obroc[4], obroc[0]]),
        (3, 7) => new string([obroc[2], obroc[6], obroc[10], '/', obroc[1], obroc[5], obroc[9], '/', obroc[8], obroc[4], obroc[0]]),
        (_, _) => throw new ArgumentException("Błędne dane")
    };

    private List<string> PobierzFragment(int x, int y, int dlugosc)
    {
        List<string> wynik = [];
        for(int i = 0; i < dlugosc; i++)
        {
            wynik.Add(string.Empty);
        }

        for(int i = 0; i < dlugosc; i++)
        {
            wynik[i] = this._ObecnaWersja[y + i].Substring(x, dlugosc);
        }

        return wynik;
    }

    public string PokazRozwiazanie()
    {
        return this._Wynik.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }

    private record Regula(string Wzor, string Zamiana);
}