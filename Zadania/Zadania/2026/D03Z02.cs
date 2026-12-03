using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Zadania._2026;

public class D03Z02 : IZadanie
{
    private List<char[]> _Mapa;
	private readonly int _Szerokosc;
	private readonly int _Wysokosc;
	private HashSet<(Punkt LG, Punkt PG, Punkt LD, Punkt PD)> _Wierzcholki;

    public D03Z02(bool daneTestowe = false)
    {
		this._Mapa = [];
		this._Wierzcholki = [];
		string linia;

        StreamReader sr = new(new FileStream(daneTestowe ? "F:\\Nowy folder\\AdventOfCode\\AdventOfCode\\bin\\Debug\\net11.0-windows\\Dane\\2026\\03\\proba.txt" : "F:\\Nowy folder\\AdventOfCode\\AdventOfCode\\bin\\Debug\\net11.0-windows\\Dane\\2026\\03\\dane.txt", FileMode.Open, FileAccess.Read));

        while((linia = sr.ReadLine()) is not null)
		{
			this._Mapa.Add(linia.ToCharArray());
		}

        sr.Close();

		this._Wysokosc = this._Mapa.Count;
		this._Szerokosc = this._Mapa[0].Length;
    }

    public void RozwiazanieZadania()
    {
		for(int y = 0; y < this._Wysokosc; y++)
		{
			for(int x = 0; x < this._Szerokosc; x++)
			{
				this.SprawdzKwadraty(x, y);
			}
		}
    }

	private void SprawdzKwadraty(int x, int y)
	{
		Punkt LG, PG, LD, PD;

		for(int sprawdzanaSzerokosc = 1; sprawdzanaSzerokosc < this._Szerokosc; sprawdzanaSzerokosc++)
		{
			if(x + sprawdzanaSzerokosc >= this._Szerokosc || y + sprawdzanaSzerokosc >= this._Wysokosc)
			{
				sprawdzanaSzerokosc = this._Szerokosc;
				continue;
			}

			for(int obrot = 0; y + obrot < this._Wysokosc; obrot++)
			{
				/* lewy górny róg przesówa się na prawo */ LG = new Punkt(x + obrot, y);
				/* prawy górny róg przesówa się na dół */ PG = new Punkt(x + sprawdzanaSzerokosc, y + obrot);
				/* lewy dolny róg przesówa się do góry */ LD = new Punkt(x, y + sprawdzanaSzerokosc - obrot);
				/* prawy dolny róg przesówa się na lewo */ PD = new Punkt(x + sprawdzanaSzerokosc - obrot, y + sprawdzanaSzerokosc);
			
				if(this.CzyPunkJestPrawidlowy(LG) && this.CzyPunkJestPrawidlowy(PG) && this.CzyPunkJestPrawidlowy(LD) && this.CzyPunkJestPrawidlowy(PD) && !this._Wierzcholki.Any(r => r.LG.Equals(LD)))
				{
					this._Wierzcholki.Add((LG, PG, LD, PD));
				}
			}
		}
	}

	private bool CzyPunkJestPrawidlowy(Punkt punkt)
	{
		return punkt.X >= 0 && punkt.X < this._Szerokosc && punkt.Y >= 0 && punkt.Y < this._Wysokosc && this._Mapa[punkt.Y][punkt.X].Equals('#');
	}

    public string PokazRozwiazanie()
    {
        return this._Wierzcholki.Count.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }

	private record Punkt(int X, int Y);
}