using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Zadania._2026;

public class D02Z02 : IZadanie
{
	private enum Roznica
	{
		Mniejsze = -1,
		Rowne = 0,
		Wieksze = 1
	}

    private UInt64 _Wynik;
    private string _Droga;
	private string _Mapa;

    public D02Z02(bool daneTestowe = false)
    {
		this._Wynik = 0;
		this._Mapa = "roygbv";

        StreamReader sr = new(new FileStream(daneTestowe ? ".\\Dane\\2026\\02\\proba.txt" : ".\\Dane\\2026\\02\\dane.txt", FileMode.Open, FileAccess.Read));

        this._Droga = sr.ReadToEnd();

        sr.Close();
    }

    public void RozwiazanieZadania()
    {
        int indeksStary = 0, indeksNowy;

		this.ZmienDroge();

		foreach(char c in this._Droga)
		{
			indeksNowy = this._Mapa.IndexOf(c);

            this._Wynik += this.SprawdzRozniceNowegoIndeksu(indeksStary, indeksNowy) switch
            {
                Roznica.Wieksze => Convert.ToUInt64(indeksNowy + (this._Mapa.Length - indeksStary)),
                Roznica.Mniejsze => Convert.ToUInt64(indeksNowy - indeksStary),
                _ => Convert.ToUInt64(this._Mapa.Length),
            };

            indeksStary = indeksNowy;
		}
    }

	private void ZmienDroge()
	{
		StringBuilder sb = new StringBuilder();
		int obecnaLitera = 0, ileLiter;

		while(this._Droga.Length > 0)
		{
			if((ileLiter = this._Droga.Count(this._Mapa[obecnaLitera])) > 0)
			{
				for(int i = 0; i < ileLiter; i++)
				{
					sb.Append(this._Mapa[obecnaLitera]);
				}

				this._Droga = this._Droga.Replace(this._Mapa[obecnaLitera].ToString(), "");
			}

			obecnaLitera = (obecnaLitera - 1 + this._Mapa.Length) % this._Mapa.Length;
		}

		this._Droga = sb.ToString();
	}

	private Roznica SprawdzRozniceNowegoIndeksu(int staryIndeks, int nowyIndeks)
	{
		if(staryIndeks < nowyIndeks)
		{
			return Roznica.Mniejsze;
		}

		if(staryIndeks > nowyIndeks)
		{
			return Roznica.Wieksze;
		}

		return Roznica.Rowne;
	}

    public string PokazRozwiazanie()
    {
        return this._Wynik.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }
}