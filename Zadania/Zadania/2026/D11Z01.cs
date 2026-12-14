using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Zadania._2026;

public partial class D11Z01 : IZadanie
{
	private Int64 _Wynik;
	private MatchCollection _OperacjeSpis;

	[GeneratedRegex(@"acc = ((?'operacjaA'[-]?[0-9]{1,})|(acc)) (?'operacjaZnak'[+-]) ((?'operacjaB'[-]?[0-9]{1,})|(acc))( if acc (?'warunekZnak'[<>]) (?'warunekLiczba'[-]?[0-9]{1,}))?")]
    private static partial Regex LiniaOperacjiRegex { get; }

	public D11Z01(bool daneTestowe = false)
    {
		this._Wynik = 2026;
		StreamReader sr = new(new FileStream(daneTestowe ? ".\\bin\\Debug\\net11.0-windows\\Dane\\2026\\11\\proba.txt" : ".\\bin\\Debug\\net11.0-windows\\Dane\\2026\\11\\dane.txt", FileMode.Open, FileAccess.Read));

		this._OperacjeSpis = LiniaOperacjiRegex.Matches(sr.ReadToEnd());

        sr.Close();
    }

    public void RozwiazanieZadania()
    {
		foreach (Match m in this._OperacjeSpis)
		{
			if(!m.Groups["warunekZnak"].Success)
			{
				switch(m.Groups["operacjaA"].Success)
				{
					case true:
						this._Wynik = m.Groups["operacjaZnak"].Value.Equals("+") ? Convert.ToInt64(m.Groups["operacjaA"].Value) + this._Wynik : Convert.ToInt64(m.Groups["operacjaA"].Value) - this._Wynik;
						break;
					case false:
						this._Wynik = m.Groups["operacjaZnak"].Value.Equals("+") ? this._Wynik + Convert.ToInt64(m.Groups["operacjaB"].Value) : this._Wynik - Convert.ToInt64(m.Groups["operacjaB"].Value);
						break;
				}
			}

			if(m.Groups["warunekZnak"].Success)
			{
				switch(m.Groups["warunekZnak"].Value)
				{
					case "<":
						if(this._Wynik < Convert.ToInt64(m.Groups["warunekLiczba"].Value))
						{
							switch(m.Groups["operacjaA"].Success)
							{
								case true:
									this._Wynik = m.Groups["operacjaZnak"].Value.Equals("+") ? Convert.ToInt64(m.Groups["operacjaA"].Value) + this._Wynik : Convert.ToInt64(m.Groups["operacjaA"].Value) - this._Wynik;
									break;
								case false:
									this._Wynik = m.Groups["operacjaZnak"].Value.Equals("+") ? this._Wynik + Convert.ToInt64(m.Groups["operacjaB"].Value) : this._Wynik - Convert.ToInt64(m.Groups["operacjaB"].Value);
									break;
							}
						}
						break;
					case ">":
						if(this._Wynik > Convert.ToInt64(m.Groups["warunekLiczba"].Value))
						{
							switch(m.Groups["operacjaA"].Success)
							{
								case true:
									this._Wynik = m.Groups["operacjaZnak"].Value.Equals("+") ? Convert.ToInt64(m.Groups["operacjaA"].Value) + this._Wynik : Convert.ToInt64(m.Groups["operacjaA"].Value) - this._Wynik;
									break;
								case false:
									this._Wynik = m.Groups["operacjaZnak"].Value.Equals("+") ? this._Wynik + Convert.ToInt64(m.Groups["operacjaB"].Value) : this._Wynik - Convert.ToInt64(m.Groups["operacjaB"].Value);
									break;
							}
						}
						break;
				}
			}
		}
    }

	public string PokazRozwiazanie()
    {
		return this._Wynik.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }
}