using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Zadania._2017;

public class D22Z02 : IZadanie
{
    private int _Wynik;
    private List<char[]> _Mapa;
    private Punkt _Punkt { get; set; }
    private int _Szerokosc { get { return this._Mapa is not null ? this._Mapa[0].Length : -1; } }
    private int _Wysokosc { get { return this._Mapa is not null ? this._Mapa.Count : -1; } }

    public D22Z02(bool daneTestowe = false)
    {
        this._Wynik = 0;

        StreamReader sr = new StreamReader(new FileStream(daneTestowe ? ".\\Dane\\2017\\22\\proba.txt" : ".\\Dane\\2017\\22\\dane.txt", FileMode.Open, FileAccess.Read));

        this._Mapa = [.. sr.ReadToEnd().Split("\r\n").Select(linia => linia.ToCharArray())];

        sr.Close();

        this._Punkt = new Punkt()
        {
            X = this._Szerokosc / 2,
            Y = this._Wysokosc / 2,
            Kierunek = Kierunek.Gora
        };
    }

    public void RozwiazanieZadania()
    {
        int maksRuchy = 10_000_000;
        Punkt staryPunkt;

        for(int i = 0; i < maksRuchy; i++)
        {
            staryPunkt = new Punkt
            {
                X = this._Punkt.X,
                Y = this._Punkt.Y,
                Kierunek = this._Punkt.Kierunek
            };

            // c / . -> w -> i / # -> f
            switch (this._Mapa[this._Punkt.Y][this._Punkt.X])
            {
                case '.':
                    this.ZmienKierunek(Kierunek.Lewo);
                    this._Mapa[this._Punkt.Y][this._Punkt.X] = 'w';
                    this.PrzesunPunkt();
                    break;
                case 'w':
                    this._Wynik++;
                    this._Mapa[this._Punkt.Y][this._Punkt.X] = '#';
                    this.PrzesunPunkt();
                    break;
                case '#':
                    this.ZmienKierunek(Kierunek.Prawo);
                    this._Mapa[this._Punkt.Y][this._Punkt.X] = 'f';
                    this.PrzesunPunkt();
                    break;
                case 'f':
                    this.ZmienKierunek();

                    this._Mapa[this._Punkt.Y][this._Punkt.X] = '.';
                    this.PrzesunPunkt();
                    break;
            }
        }
    }

    private void ZmienKierunek(Kierunek kierunek)
    {
        switch (kierunek, this._Punkt.Kierunek)
        {
            case (Kierunek.Lewo, Kierunek.Lewo):
                this._Punkt.Kierunek = Kierunek.Dol;
                break;
            case (Kierunek.Lewo, Kierunek.Gora):
                this._Punkt.Kierunek = Kierunek.Lewo;
                break;
            case (Kierunek.Lewo, Kierunek.Prawo):
                this._Punkt.Kierunek = Kierunek.Gora;
                break;
            case (Kierunek.Lewo, Kierunek.Dol):
                this._Punkt.Kierunek = Kierunek.Prawo;
                break;
            case (Kierunek.Prawo, Kierunek.Lewo):
                this._Punkt.Kierunek = Kierunek.Gora;
                break;
            case (Kierunek.Prawo, Kierunek.Gora):
                this._Punkt.Kierunek = Kierunek.Prawo;
                break;
            case (Kierunek.Prawo, Kierunek.Prawo):
                this._Punkt.Kierunek = Kierunek.Dol;
                break;
            case (Kierunek.Prawo, Kierunek.Dol):
                this._Punkt.Kierunek = Kierunek.Lewo;
                break;
        }
    }

    private void ZmienKierunek()
    {
        switch(this._Punkt.Kierunek)
        {
            case Kierunek.Lewo:
                this._Punkt.Kierunek = Kierunek.Prawo;
                break;
            case Kierunek.Gora:
                this._Punkt.Kierunek = Kierunek.Dol;
                break;
            case Kierunek.Prawo:
                this._Punkt.Kierunek = Kierunek.Lewo;
                break;
            case Kierunek.Dol:
                this._Punkt.Kierunek = Kierunek.Gora;
                break;
        }
    }

    private void PrzesunPunkt()
    {
        switch(this._Punkt.Kierunek)
        {
            case Kierunek.Lewo:
                this._Punkt.X--;
                if(this._Punkt.X < 0)
                {
                    this.PowiekszMape();
                    this._Punkt.X = 0;
                }
                break;
            case Kierunek.Gora:
                this._Punkt.Y--;
                if(this._Punkt.Y < 0)
                {
                    this.PowiekszMape();
                    this._Punkt.Y = 0;
                }
                break;
            case Kierunek.Prawo:
                this._Punkt.X++;
                if(this._Punkt.X == this._Szerokosc)
                {
                    this.PowiekszMape();
                }
                break;
            case Kierunek.Dol:
                this._Punkt.Y++;
                if(this._Punkt.Y == this._Wysokosc)
                {
                    this.PowiekszMape();
                }
                break;
        }
    }

    private void PowiekszMape()
    {
        char[] tmp;
        switch(this._Punkt.Kierunek)
        {
            case Kierunek.Lewo:
                tmp = new char[this._Szerokosc + 1];

                for (int i = 0; i < this._Wysokosc; i++)
                {
                    tmp[0] = '.';
                    Array.Copy(this._Mapa[i], 0, tmp, 1, this._Mapa[i].Length);
                    this._Mapa[i] = new char[tmp.Length];
                    Array.Copy(tmp, this._Mapa[i], tmp.Length);
                }
                break;
            case Kierunek.Gora:
                tmp = new char[this._Szerokosc];
                
                Array.Fill(tmp, '.');

                this._Mapa.Insert(0, tmp);
                break;
            case Kierunek.Prawo:
                tmp = new char[this._Szerokosc + 1];

                for (int i = 0; i < this._Wysokosc; i++)
                {
                    tmp[^1] = '.';
                    Array.Copy(this._Mapa[i], 0, tmp, 0, this._Mapa[i].Length);
                    this._Mapa[i] = new char[tmp.Length];
                    Array.Copy(tmp, this._Mapa[i], tmp.Length);
                }
                break;
            case Kierunek.Dol:
                tmp = new char[this._Szerokosc];

                Array.Fill(tmp, '.');

                this._Mapa.Add(tmp);
                break;
        }
    }

    public string PokazRozwiazanie()
    {
        return this._Wynik.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }

    private record Punkt
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Kierunek Kierunek { get; set; }
    }

    private enum Kierunek
    {
        Gora,
        Prawo,
        Dol,
        Lewo
    }
}