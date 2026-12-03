using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace Zadania._2026;

public class D03Z01 : IZadanie
{
    private List<char[]> _Mapa;
	private readonly int _Szerokosc;
	private readonly int _Wysokosc;
	private HashSet<(Punkt LG, Punkt PG, Punkt LD, Punkt PD)> _Rogi;

    public D03Z01(bool daneTestowe = false)
    {
		this._Mapa = [];
		this._Rogi = [];
		string linia;

        StreamReader sr = new(new FileStream(daneTestowe ? ".\\2026\\03\\proba.txt" : ".\\Dane\\2026\\03\\dane.txt", FileMode.Open, FileAccess.Read));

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
				this.SprawdzKwadraty(x, y, this._Szerokosc);
			}
		}
    }

	private void SprawdzKwadraty(int x, int y, int szerokosc)
	{
		for(int i = 1; i < szerokosc; i++)
		{
			if(x + i < this._Szerokosc && y + i < this._Wysokosc)
			{
				if(this._Mapa[y][x].Equals('#') && this._Mapa[y + i][x].Equals('#') && this._Mapa[y][x + i].Equals('#') && this._Mapa[y + i][x + i].Equals('#'))
				{
					this._Rogi.Add((new Punkt(x, y), new Punkt(x + i, y), new Punkt(x, y + i), new Punkt(x + i, y + i)));
				}
			}
		}
	}

    public string PokazRozwiazanie()
    {
        return this._Rogi.Count.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }

	private record Punkt(int X, int Y);
}