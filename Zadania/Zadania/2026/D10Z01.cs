using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Zadania._2026;

public partial class D10Z01 : IZadanie
{
	private Int64 _Wynik;
	private List<List<char[]>> _Mapy;
	private int _MinimalnaOdleglosc;

	public D10Z01(bool daneTestowe = false)
    {
		this._Wynik = 1;
		this._Mapy = [];
		this._Mapy.Add([]);
		string daneWejsciowe;
		StreamReader sr = new(new FileStream(daneTestowe ? ".\\bin\\Debug\\net11.0-windows\\Dane\\2026\\10\\proba.txt" : ".\\bin\\Debug\\net11.0-windows\\Dane\\2026\\10\\dane.txt", FileMode.Open, FileAccess.Read));

		while((daneWejsciowe = sr.ReadLine()) is not null)
		{
			if(daneWejsciowe.Equals(string.Empty))
			{
				this._Mapy.Add([]);
				continue;
			}
			this._Mapy[^1].Add(daneWejsciowe.ToCharArray());
		}

        sr.Close();
    }

    public void RozwiazanieZadania()
    {
		List<Punkt> OdwiedzonePunkty;
		Punkt[] punktyPoczatkowe, punktyKoncowe;
		int suma, obecnaGrupa = 0;

		foreach(List<char[]> mapa in this._Mapy)
		{
			OdwiedzonePunkty= [];
			suma = 0;
			punktyPoczatkowe = new Punkt[mapa[1].Count(p => p.Equals('@'))];
			punktyKoncowe = new Punkt[punktyPoczatkowe.Length];

			for(int i = 1, j = 0, k = 0; i < mapa[0].Length; i++)
			{
				if(mapa[1][i].Equals('@'))
				{
					punktyPoczatkowe[j] = new Punkt(i, 1);
					j++;
				}

				if(mapa[^2][i].Equals('S'))
				{
					punktyKoncowe[k] = new Punkt(i, mapa.Count - 2);
					k++;
				}
			}

			for(int obecnyRobot = 0; obecnyRobot < punktyPoczatkowe.Length; obecnyRobot++)
			{
				this._MinimalnaOdleglosc = int.MaxValue;
				this.DFS(punktyPoczatkowe[obecnyRobot], punktyKoncowe[obecnyRobot], 0, [], obecnaGrupa);
				suma += this._MinimalnaOdleglosc;
			}

			Debug.WriteLine(suma);
			this._Wynik *= suma;
			obecnaGrupa++;
		}
    }

	private void DFS(Punkt obecnyPunkt, Punkt punktKoncowy, int odleglosc, Stack<Punkt> punktyOdwiedzone, int obecnaGrupa)
	{
		Punkt punktTmp;
		if(obecnyPunkt.X == punktKoncowy.X && obecnyPunkt.Y == punktKoncowy.Y)
		{
			if(this._MinimalnaOdleglosc > odleglosc)
			{
				this._MinimalnaOdleglosc = odleglosc;
			}
			return;
		}

		punktTmp = obecnyPunkt with { X = obecnyPunkt.X - 1 };
		if(!this._Mapy[obecnaGrupa][punktTmp.Y][punktTmp.X].Equals('#') && !punktyOdwiedzone.Any(p => p.X == punktTmp.X && p.Y == punktTmp.Y))
		{
			punktyOdwiedzone.Push(punktTmp);
			this.DFS(punktTmp, punktKoncowy, odleglosc + 1, punktyOdwiedzone, obecnaGrupa);
			punktyOdwiedzone.Pop();
		}

		punktTmp = obecnyPunkt with { X = obecnyPunkt.X + 1 };
		if(!this._Mapy[obecnaGrupa][punktTmp.Y][punktTmp.X].Equals('#') && !punktyOdwiedzone.Any(p => p.X == punktTmp.X && p.Y == punktTmp.Y))
		{
			punktyOdwiedzone.Push(punktTmp);
			this.DFS(punktTmp, punktKoncowy, odleglosc + 1, punktyOdwiedzone, obecnaGrupa);
			punktyOdwiedzone.Pop();
		}

		punktTmp = obecnyPunkt with { Y = obecnyPunkt.Y - 1 };
		if(!this._Mapy[obecnaGrupa][punktTmp.Y][punktTmp.X].Equals('#') && !punktyOdwiedzone.Any(p => p.X == punktTmp.X && p.Y == punktTmp.Y))
		{
			punktyOdwiedzone.Push(punktTmp);
			this.DFS(punktTmp, punktKoncowy, odleglosc + 1, punktyOdwiedzone, obecnaGrupa);
			punktyOdwiedzone.Pop();
		}

		punktTmp = obecnyPunkt with { Y = obecnyPunkt.Y + 1 };
		if(!this._Mapy[obecnaGrupa][punktTmp.Y][punktTmp.X].Equals('#') && !punktyOdwiedzone.Any(p => p.X == punktTmp.X && p.Y == punktTmp.Y))
		{
			punktyOdwiedzone.Push(punktTmp);
			this.DFS(punktTmp, punktKoncowy, odleglosc + 1, punktyOdwiedzone, obecnaGrupa);
			punktyOdwiedzone.Pop();
		}
	}

	public string PokazRozwiazanie()
    {
		return this._Wynik.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }

	private record Punkt(int X, int Y);
}