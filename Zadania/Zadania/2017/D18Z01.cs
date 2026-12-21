using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Zadania._2017;

public partial class D18Z01 : IZadanie
{
    private Tablet _Tablet;

    public D18Z01(bool daneTestowe = false)
    {
        StreamReader sr = new StreamReader(new FileStream(daneTestowe ? ".\\bin\\Debug\\net11.0-windows\\Dane\\2017\\18\\proba.txt" : ".\\bin\\Debug\\net11.0-windows\\Dane\\2017\\18\\dane.txt", FileMode.Open, FileAccess.Read));

        this._Tablet = new Tablet(sr.ReadToEnd());

        sr.Close();
    }

    public void RozwiazanieZadania()
    {
        this._Tablet.PrzetworzProgram();
    }

    public string PokazRozwiazanie()
    {
        return this._Tablet.ZagranaCzestotliwosc.ToString("N0", CultureInfo.CreateSpecificCulture("pl-PL"));
    }

    private partial class Tablet
    {

        private Dictionary<char, Int64> _Rejestry;
        private Int64 _ObecnaInstrukcja;
        private Instrukcja[] _SpisInstrukcji;
        public Int64 ZagranaCzestotliwosc { get; private set; }

        [GeneratedRegex(@"(?'komenda'[a-z]{3})(?: )(?'rejestr'[a-z]{1}|\d{0,6})((?: )(?'wartosc'(([-]?[0-9]{1,10})|[a-z]){1}))?")]
        private static partial Regex InstrukcjeSpis { get; }

        public Tablet(string instrukcje)
        {
            this._Rejestry = [];
            this.ZagranaCzestotliwosc = 0;
            MatchCollection mc = InstrukcjeSpis.Matches(instrukcje);
            this._SpisInstrukcji = new Instrukcja[mc.Count];
            int i = 0;

            foreach(Match m in mc)
            {
                this._SpisInstrukcji[i] = new Instrukcja(
                    m.Groups["komenda"].Value,
                    char.IsDigit(m.Groups["rejestr"].Value[0]) ? (null, Convert.ToInt32(m.Groups["rejestr"].Value)) : (m.Groups["rejestr"].Value[0], null),
                    m.Groups["wartosc"].Success ? char.IsDigit(m.Groups["wartosc"].Value[^1]) ? (null, Convert.ToInt32(m.Groups["wartosc"].Value)) : (m.Groups["wartosc"].Value[0], null) : null);
                i++;
            }
        }

        public void PrzetworzProgram()
        {
            for(this._ObecnaInstrukcja = 0; this._ObecnaInstrukcja < this._SpisInstrukcji.Length;)
            {
                switch(this._SpisInstrukcji[this._ObecnaInstrukcja].Komenda)
                {
                    case "set":
                        this.SET();
                        this._ObecnaInstrukcja++;
                        break;
                    case "add":
                        this.ADD();
                        this._ObecnaInstrukcja++;
                        break;
                    case "mul":
                        this.MUL();
                        this._ObecnaInstrukcja++;
                        break;
                    case "mod":
                        this.MOD();
                        this._ObecnaInstrukcja++;
                        break;
                    case "jgz":
                        this.JGZ();
                        break;
                    case "snd":
                        this.SND();
                        this._ObecnaInstrukcja++;
                        break;
                    case "rcv":
                        this.RCV();
                        this._ObecnaInstrukcja++;
                        break;
                }
            }
        }

        private void SET()
        {
            // set a 3
            // set b a

            // set a 3
            if(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.HasValue && this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.HasValue)
            {
                if(!this._Rejestry.TryAdd(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value, this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.Value))
                {
                    this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] = this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.Value;
                }
                return;
            }

            // set b a
            if(this._Rejestry.ContainsKey(this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.NazwaRejestru.Value))
            {
                if(!this._Rejestry.TryAdd(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value, this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.NazwaRejestru.Value]))
                {
                    this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] = this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.NazwaRejestru.Value];
                }
            }
        }

        private void ADD()
        {
            if(this._Rejestry.ContainsKey(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value))
            {
                this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] += this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.Value;
            }
        }

        private void MUL()
        {
            // mul a 3
            // mul a a

            // mul a 3
            if(this._Rejestry.TryGetValue(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value, out _) && this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.HasValue)
            {
                this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] *= this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.Value;
                return;
            }

            // mul a a
            if(this._Rejestry.TryGetValue(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value, out Int64  wartoscA) && this._Rejestry.TryGetValue(this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.NazwaRejestru.Value, out Int64 wartoscB))
            {
                this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] = wartoscA * wartoscB;
                return;
            }
        }

        private void MOD()
        {
            // mod a 3
            // mod a p

            if(!this._Rejestry.ContainsKey(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value))
            {
                return;
            }

            this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] %= this._SpisInstrukcji[_ObecnaInstrukcja].Wartosc.Value.Wartosc ?? this._Rejestry[this._SpisInstrukcji[_ObecnaInstrukcja].Wartosc.Value.NazwaRejestru.Value];
        }

        private void JGZ()
        {
            // jgz a 3
            // jgz a p X
            // jgz 1 3 X

            if(!this._Rejestry.ContainsKey(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value))
            {
                this._ObecnaInstrukcja++;
                return;
            }

            // JGZ a 3
            if(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.HasValue && this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.HasValue)
            {
                if(this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] > 0)
                {
                    this._ObecnaInstrukcja += this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.Value;
                    return;
                }
            }

            // JGZ a p
            if(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.HasValue && this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.NazwaRejestru.HasValue)
            {
                if(this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] > 0)
                {
                    this._ObecnaInstrukcja += this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.NazwaRejestru.Value];
                    return;
                }
            }

            // JGZ 1 3
            if(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Wartosc.HasValue && this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.HasValue)
            {
                if(this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Wartosc.Value > 0)
                {
                    this._ObecnaInstrukcja += this._SpisInstrukcji[this._ObecnaInstrukcja].Wartosc.Value.Wartosc.Value;
                    return;
                }
            }

            this._ObecnaInstrukcja++;
        }

        private void SND()
        {
            this.ZagranaCzestotliwosc =  this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value];
        }

        private void RCV()
        {
            if(this._Rejestry[this._SpisInstrukcji[this._ObecnaInstrukcja].Rejestr.Nazwa.Value] > 0)
            {
                this._ObecnaInstrukcja = this._SpisInstrukcji.Length;
            }
        }

        private record Instrukcja(string Komenda, (char? Nazwa, int? Wartosc) Rejestr, (char? NazwaRejestru, int? Wartosc)? Wartosc);
    }
}