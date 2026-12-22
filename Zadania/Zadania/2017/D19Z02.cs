using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Zadania._2017;

public class D19Z02 : IZadanie
{
    private enum Kierunek
    {
        START,
        LEWO,
        PRAWO,
        GORA,
        DOL
    }

    private List<char> _Wynik;
    private List<char[]> _Mapa;
    private Int64 _IleKrokow;

    public D19Z02(bool daneTestowe = false)
    {
        this._Wynik = [];
        this._IleKrokow = 0;
        StreamReader sr = new StreamReader(new FileStream(daneTestowe ? ".\\bin\\Debug\\net11.0-windows\\Dane\\2017\\19\\proba.txt" : ".\\bin\\Debug\\net11.0-windows\\Dane\\2017\\19\\dane.txt", FileMode.Open, FileAccess.Read));

        this._Mapa = [.. sr.ReadToEnd().Split("\r\n").Select(m => m.ToCharArray())];

        sr.Close();
    }

    private void RoznicaPunktow(Punkt p1, Punkt p2)
    {
        this._IleKrokow += Math.Abs(p1.X - p2.X) + Math.Abs(p1.Y - p2.Y);
    }

    public void RozwiazanieZadania()
    {
        Kierunek staryKierunek = Kierunek.START;
        Punkt tmp;
        Punkt p = new Punkt()
        {
            X = Array.FindIndex(this._Mapa[0], s => s.Equals('|')),
            Y = -1,
            Koniec = false
        };

        while(!p.Koniec)
        {
            if(staryKierunek != Kierunek.PRAWO)
            {
                tmp = this.Przesun(p, Kierunek.LEWO);
                if(this.PunktNaMapie(tmp) && (this._Mapa[tmp.Y][tmp.X].Equals('|') || this._Mapa[tmp.Y][tmp.X].Equals('-') || char.IsLetter(this._Mapa[tmp.Y][tmp.X])))
                {
                    tmp = NowyPunkt(p, Kierunek.LEWO);
                    this.RoznicaPunktow(tmp, p);
                    p = tmp;
                    staryKierunek = Kierunek.LEWO;
                    continue;
                }
            }

            if(staryKierunek != Kierunek.LEWO)
            {
                tmp = this.Przesun(p, Kierunek.PRAWO);
                if(this.PunktNaMapie(tmp) && (this._Mapa[tmp.Y][tmp.X].Equals('|') || this._Mapa[tmp.Y][tmp.X].Equals('-') || char.IsLetter(this._Mapa[tmp.Y][tmp.X])))
                {
                    tmp = NowyPunkt(p, Kierunek.PRAWO);
                    this.RoznicaPunktow(tmp, p);
                    p = tmp;
                    staryKierunek = Kierunek.PRAWO;
                    continue;
                }
            }

            if(staryKierunek != Kierunek.GORA)
            {
                tmp = this.Przesun(p, Kierunek.DOL);
                if(this.PunktNaMapie(tmp) && (this._Mapa[tmp.Y][tmp.X].Equals('|') || this._Mapa[tmp.Y][tmp.X].Equals('-') || char.IsLetter(this._Mapa[tmp.Y][tmp.X])))
                {
                    tmp = NowyPunkt(p, Kierunek.DOL);
                    this.RoznicaPunktow(tmp, p);
                    p = tmp;
                    staryKierunek = Kierunek.DOL;
                    continue;
                }
            }

            if(staryKierunek != Kierunek.DOL)
            {
                tmp = this.Przesun(p, Kierunek.GORA);
                if(this.PunktNaMapie(tmp) && (this._Mapa[tmp.Y][tmp.X].Equals('|') || this._Mapa[tmp.Y][tmp.X].Equals('-') || char.IsLetter(this._Mapa[tmp.Y][tmp.X])))
                {
                    tmp = NowyPunkt(p, Kierunek.GORA);
                    this.RoznicaPunktow(tmp, p);
                    p = tmp;
                    staryKierunek = Kierunek.GORA;
                    continue;
                }
            }
        }
    }

    private Punkt NowyPunkt(Punkt p, Kierunek k)
    {
        Punkt tmp;
        p = this.Przesun(p, k);

        while(!this._Mapa[p.Y][p.X].Equals('+'))
        {
            if(char.IsLetter(this._Mapa[p.Y][p.X]))
            {
                this._Wynik.Add(this._Mapa[p.Y][p.X]);
            }

            tmp = this.Przesun(p, k);

            if(this._Mapa[tmp.Y][tmp.X].Equals(' '))
            {
                return p with { Koniec = true };
            }

            p = tmp;
        }
        
        return p;
    }

    private Punkt Przesun(Punkt p, Kierunek k) => k switch
    {
        Kierunek.LEWO => new Punkt{ X = p.X - 1, Y = p.Y, Koniec = false },
        Kierunek.PRAWO => new Punkt{ X = p.X + 1, Y = p.Y, Koniec = false },
        Kierunek.GORA => new Punkt{ X = p.X, Y = p.Y - 1, Koniec = false },
        Kierunek.DOL => new Punkt{ X = p.X, Y = p.Y + 1, Koniec = false },
    };

    private bool PunktNaMapie(Punkt p)
    {
        return p.X >= 0 && p.X < this._Mapa[0].Length && p.Y >= 0 && p.Y < this._Mapa.Count;
    }

    public string PokazRozwiazanie()
    {
        return this._IleKrokow.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }

    private record Punkt
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool Koniec { get; set; }
    }
}