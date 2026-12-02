using System;
using System.Globalization;
using System.IO;

namespace Zadania._2026;

public class D02Z01 : IZadanie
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

    public D02Z01(bool daneTestowe = false)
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