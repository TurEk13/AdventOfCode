using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Zadania._2026;

public partial class D07Z01 : IZadanie
{
	private List<Punkt> _Punkty;
	private HashSet<Punkt> _ZnanePunkty;
	private Punkt _Wynik;
	
    [GeneratedRegex(@"^(?'nazwaPunktu'[A-Z]{1,}) is at (?'X'[0-9]{1,}),(?'Y'[0-9]{1,})$")]
    private static partial Regex PointPatternAtr { get; }

    [GeneratedRegex(@"^(?'nazwaPunktu'[A-Z]{1,}) is (?'X'[-+][0-9]{1,}),(?'Y'[-+][0-9]{1,}) from (?'odPunktu'[A-Z]{1,})$")]
    private static partial Regex PointFromAtr { get; }

    [GeneratedRegex(@"^(?'nazwaPunktu'[A-Z]{1,}) is between (?'punktStart'[A-Z]{1,}) and (?'punktStop'[A-Z]{1,})$")]
    private static partial Regex PointBetweenAtr { get; }


    public D07Z01(bool daneTestowe = false)
    {
		this._Punkty = [];
		this._ZnanePunkty = [];
		string linia;
		Match m;
		StreamReader sr = new(new FileStream(daneTestowe ? ".\\bin\\Debug\\net11.0-windows\\Dane\\2026\\07\\proba.txt" : ".\\bin\\Debug\\net11.0-windows\\Dane\\2026\\07\\dane.txt", FileMode.Open, FileAccess.Read));

		Regex PointPattern = PointPatternAtr;
		Regex PointFrom = PointFromAtr;
		Regex PointBetween = PointBetweenAtr;

        while((linia = sr.ReadLine()) is not null)
		{
			if((m = PointPattern.Match(linia)).Success)
			{
				Punkt p = new Punkt(m.Groups["nazwaPunktu"].Value, new Wspolrzedne(Convert.ToInt32(m.Groups["X"].Value), Convert.ToInt32(m.Groups["Y"].Value)));

				this._Punkty.Add(p);
				this._ZnanePunkty.Add(p);
				continue;
			}

			if((m = PointFrom.Match(linia)).Success)
			{
				this._Punkty.Add(new PunktOd(m.Groups["nazwaPunktu"].Value, Convert.ToInt32(m.Groups["X"].Value), Convert.ToInt32(m.Groups["Y"].Value), m.Groups["odPunktu"].Value));
				continue;
			}

			if((m = PointBetween.Match(linia)).Success)
			{
				this._Punkty.Add(new PunktPomiedzy(m.Groups["nazwaPunktu"].Value, m.Groups["punktStart"].Value, m.Groups["punktStop"].Value));
			}
		}

        sr.Close();
    }

    public void RozwiazanieZadania()
    {
		this._Wynik = this.ZnajdzLokalizacje(this._Punkty.First(p => p.Nazwa.Equals("SHOVEL")));
    }

	private Punkt? ZnajdzLokalizacje(Punkt punkt)
	{
		Punkt? tmpA, tmpB;

        if (punkt is PunktPomiedzy pp)
        {
            tmpA = this._ZnanePunkty.FirstOrDefault(zp => zp.Nazwa.Equals(pp.OdPunktu));

			if(tmpA is null)
			{
				tmpA = this.ZnajdzLokalizacje(this._Punkty.First(p => p.Nazwa.Equals(pp.OdPunktu)));
			}
			
			tmpB = this._ZnanePunkty.FirstOrDefault(zp => zp.Nazwa.Equals(pp.DoPunktu));

			if(tmpB is null)
			{
				tmpB = this.ZnajdzLokalizacje(this._Punkty.First(p => p.Nazwa.Equals(pp.DoPunktu)));
			}

			punkt.Wspolrzedne.X = (tmpA.Wspolrzedne.X + tmpB.Wspolrzedne.X) / 2;
			punkt.Wspolrzedne.Y = (tmpA.Wspolrzedne.Y + tmpB.Wspolrzedne.Y) / 2;
			this._ZnanePunkty.Add(punkt);
			return punkt;
        }

		if(punkt is PunktOd po)
		{
			tmpA = this._ZnanePunkty.FirstOrDefault(zp => zp.Nazwa.Equals(po.Nazwa));

			if(tmpA is null)
			{
				tmpA = this.ZnajdzLokalizacje(this._Punkty.First(p => p.Nazwa.Equals(po.OdPunktu)));
			}

			punkt.Wspolrzedne.X = tmpA.Wspolrzedne.X + po.Przesuniecie.X;
			punkt.Wspolrzedne.Y = tmpA.Wspolrzedne.Y + po.Przesuniecie.Y;
			this._ZnanePunkty.Add(punkt);
			return punkt;
		}

		return this._ZnanePunkty.First(p => p.Nazwa.Equals(punkt.Nazwa));
    }

	public string PokazRozwiazanie()
    {
        return $"Lokalizacja łopaty: [{this._Wynik.Wspolrzedne.X}, {this._Wynik.Wspolrzedne.Y}]";
    }

	private record Wspolrzedne
	{
		public int X;
		public int Y;

		public Wspolrzedne(int X = -1, int Y = -1) => (X, Y) = (this.X = X, this.Y = Y);
	}

	private record Punkt
	{
		public string Nazwa;
		public Wspolrzedne Wspolrzedne;

		public Punkt(string Nazwa, Wspolrzedne Wspolrzedne) => (Nazwa, Wspolrzedne) = (this.Nazwa = Nazwa, this.Wspolrzedne = Wspolrzedne);
	}

	private record PunktPomiedzy : Punkt
	{
		public string OdPunktu;
		public string DoPunktu;

		public PunktPomiedzy(string nazwa, string odPunktu, string doPunktu) : base(nazwa, new Wspolrzedne())
		{
			this.OdPunktu = odPunktu;
			this.DoPunktu = doPunktu;
		}
	}

	private record PunktOd : Punkt
	{
		public Wspolrzedne Przesuniecie;
		public string OdPunktu;

		public PunktOd(string nazwa, int deltaX, int deltaY, string odPunktu) : base(nazwa, new Wspolrzedne())
		{
			this.Przesuniecie = new Wspolrzedne(deltaX, deltaY);
			this.OdPunktu = odPunktu;
		}
	}
}