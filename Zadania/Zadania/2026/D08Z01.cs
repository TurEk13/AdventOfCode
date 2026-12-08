using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Zadania._2026;

public partial class D08Z01 : IZadanie
{
	private string _Wynik;
	private string _Seed;
	private int _PierwszyZnakHasla;
	private int _DlugoscHasla;

	public D08Z01(bool daneTestowe = false)
    {
		string daneWejsciowe;
		StreamReader sr = new(new FileStream(daneTestowe ? ".\\bin\\Debug\\net11.0-windows\\Dane\\2026\\08\\proba.txt" : ".\\bin\\Debug\\net11.0-windows\\Dane\\2026\\08\\dane.txt", FileMode.Open, FileAccess.Read));

		daneWejsciowe = sr.ReadToEnd();

        sr.Close();

		Match m = Regex.Match(daneWejsciowe, @"Seed: (?'seed'[a-z]{1,})");
		this._Seed = m.Groups["seed"].Value;

		m = Regex.Match(daneWejsciowe, @"Password start: (?'pierwszyZnak'[0-9]{1,})");
		this._PierwszyZnakHasla = Convert.ToInt32(m.Groups["pierwszyZnak"].Value);

		m = Regex.Match(daneWejsciowe, @"Password length: (?'dlugoscHasla'[0-9]{1,})");
		this._DlugoscHasla = Convert.ToInt32(m.Groups["dlugoscHasla"].Value);
		
    }

    public void RozwiazanieZadania()
    {
		int pobierzZnaki = 1, obecnaPozycja = 0;

		List<char> Haslo = [.. this._Seed.Select(c => c)];
		
        while(Haslo.Count < this._PierwszyZnakHasla + this._DlugoscHasla)
		{
			Haslo.AddRange(Haslo.Skip(obecnaPozycja).Take(pobierzZnaki).Reverse());
			obecnaPozycja++;
			pobierzZnaki++;
		}

		this._Wynik = new string([.. Haslo.Skip(this._PierwszyZnakHasla - 1).Take(this._DlugoscHasla)]);
    }

	public string PokazRozwiazanie()
    {
		return this._Wynik;	
    }
}