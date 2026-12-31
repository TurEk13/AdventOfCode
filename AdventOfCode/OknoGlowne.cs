using System;
using Microsoft.Extensions.Configuration;
using System.Windows.Forms;
using Zadania;

namespace AdventOfCode;

public partial class OknoGlowne : Form
{
    private int _Rok;
    private int _Dzien;
    private int _Zadanie;

    private IZadanie wykonajZadanie;

    public OknoGlowne()
    {
        InitializeComponent();

        RokComboBox.Items.AddRange(["2015", "2016", "2017", "2024", "2025", "2026"]);
        DzienComboBox.Items.AddRange(["1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25"]);

        IConfiguration ustawieniaJSON = new ConfigurationBuilder().AddJsonFile("Ustawienia.json").AddEnvironmentVariables().Build();

        Ustawienia ustawienia = ustawieniaJSON.GetRequiredSection("Ustawienia").Get<Ustawienia>();

        this.RokComboBox.SelectedItem = ustawienia.ObecneZadanie.Rok.ToString();
        this.DzienComboBox.SelectedItem = ustawienia.ObecneZadanie.Dzien.ToString();
        this.ZadanieComboBox.SelectedItem = ustawienia.ObecneZadanie.Zadanie.ToString();
    }

    private void TestButton_Click(object sender, EventArgs e)
    {
        this._Rok = Convert.ToInt32(this.RokComboBox.SelectedItem);
        this._Dzien = Convert.ToInt32(this.DzienComboBox.SelectedItem);
        this._Zadanie = this.ZadanieComboBox.SelectedIndex;
        DateTimeOffset start = DateTimeOffset.MinValue, stop = DateTimeOffset.MinValue;
        TimeSpan ts;

        this.WynikTextBox.Text = $"{this._Rok} {this._Dzien} {this._Zadanie}";

        switch (this._Rok)
        {
            case 2015:
                switch (this._Dzien)
                {
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D04Z01(true) : throw new NotImplementedException();
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D07Z01(true) : throw new NotImplementedException();
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D08Z01(true) : new Zadania._2015.D08Z02(true);
                        break;
                    case 9:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D09Z01(true) : throw new NotImplementedException();
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D10Z01(true) : throw new NotImplementedException();
                        break;
                    case 11:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D11Z01(true) : throw new NotImplementedException();
                        break;
                    case 12:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D12Z01(true) : new Zadania._2015.D12Z02(true);
                        break;
                    case 13:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D13Z01(true) : throw new NotImplementedException();
                        break;
                    case 14:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D14Z01(true) : new Zadania._2015.D14Z02(true);
                        break;
                    case 15:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D15Z01(true) : new Zadania._2015.D15Z02(true);
                        break;
                    case 17:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D17Z01(true) : new Zadania._2015.D17Z02(true);
                        break;
                    case 18:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D18Z01(true) : new Zadania._2015.D18Z02(true);
                        break;
                    case 19:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D19Z01(true) : new Zadania._2015.D19Z02(true);
                        break;
                    case 22:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D22Z01(true) : new Zadania._2015.D22Z01(true);
                        break;
                    case 23:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D23Z01(true) : new Zadania._2015.D23Z01(true);
                        break;
                }
                break;
            case 2016:
                switch(this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D01Z01(true) : new Zadania._2016.D01Z02(true);
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D02Z01(true) : new Zadania._2016.D02Z02(true);
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D04Z01(true) : new Zadania._2016.D04Z02(true);
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D05Z01(true) : new Zadania._2016.D05Z02(true);
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D06Z01(true) : new Zadania._2016.D06Z02(true);
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D07Z01(true) : new Zadania._2016.D07Z02(true);
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D08Z01(true) : throw new NotImplementedException();
                        break;
                    case 9:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D09Z01(true) : new Zadania._2016.D09Z02(true);
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D10Z01(true) : throw new NotImplementedException();
                        break;
                    case 12:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D12Z01(true) : new Zadania._2016.D12Z02(true);
                        break;
                    case 13:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D13Z01(true) : new Zadania._2016.D13Z02(true);
                        break;
                    case 14:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D14Z01(true) : new Zadania._2016.D14Z02(true);
                        break;
                    case 15:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D15Z01(true) : new Zadania._2016.D15Z02(true);
                        break;
                    case 16:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D16Z01(true) : new Zadania._2016.D16Z02(true);
                        break;
                    case 17:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D17Z01(true) : new Zadania._2016.D17Z01(true);
                        break;
                    case 18:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D18Z01(true) : new Zadania._2016.D18Z02(true);
                        break;
                    case 19:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D19Z01(true) : new Zadania._2016.D19Z02(true);
                        break;
                    case 20:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D20Z01(true) : new Zadania._2016.D20Z02(true);
                        break;
                    case 21:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D21Z01(true) : new Zadania._2016.D21Z02(true);
                        break;
                    case 22:
                        this.wykonajZadanie = this._Zadanie == 0 ? throw new NotImplementedException() : throw new NotImplementedException();
                        break;
                    case 23:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D23Z01(true) : new Zadania._2016.D23Z02(true);
                        break;
                    case 24:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D24Z01(true) : new Zadania._2016.D24Z02(true);
                        break;
                    case 25:
                        this.wykonajZadanie = this._Zadanie == 0 ? throw new NotImplementedException() : throw new NotImplementedException();
                        break;
                }
                break;
            case 2017:
                switch(this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D01Z01(true) : new Zadania._2017.D01Z02(true);
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D02Z01(true) : new Zadania._2017.D02Z02(true);
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D03Z01(true) : new Zadania._2017.D03Z02(true);
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D04Z01(true) : new Zadania._2017.D04Z02(true);
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D05Z01(true) : new Zadania._2017.D05Z02(true);
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D06Z01(true) : new Zadania._2017.D06Z02(true);
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D07Z01(true) : new Zadania._2017.D07Z02(true);
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D08Z01(true) : new Zadania._2017.D08Z02(true);
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D10Z01(true) : new Zadania._2017.D10Z01(true);
                        break;
                    case 12:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D12Z01(true) : new Zadania._2017.D12Z02(true);
                        break;
                    case 13:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D13Z01(true) : new Zadania._2017.D13Z02(true);
                        break;
                    case 15:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D15Z01(true) : new Zadania._2017.D15Z02(true);
                        break;
                    case 16:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D16Z01(true) : throw new NotImplementedException();
                        break;
                    case 17:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D17Z01(true) : throw new NotImplementedException();
                        break;
                    case 18:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D18Z01(true) : throw new NotImplementedException();
                        break;
                    case 19:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D19Z01(true) : new Zadania._2017.D19Z02(true);
                        break;
                    case 21:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D21Z01(true) : new Zadania._2017.D21Z02(true);
                        break;
                    case 22:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D22Z01(true) : new Zadania._2017.D22Z02(true);
                        break;
                    case 23:
                        this.wykonajZadanie = this._Zadanie == 0 ? throw new NotImplementedException() : throw new NotImplementedException();
                        break;
                }
                break;
            case 2024:
                switch (this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D01Z01(true) : new Zadania._2024.D01Z02(true);
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D02Z01(true) : new Zadania._2024.D02Z02(true);
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D03Z01(true) : new Zadania._2024.D03Z02(true);
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D04Z01(true) : new Zadania._2024.D04Z02(true);
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D05Z01(true) : new Zadania._2024.D05Z02(true);
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D06Z01(true) : throw new NotImplementedException();
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D07Z01(true) : new Zadania._2024.D07Z02(true);
                        break;
                    case 9:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D09Z01(true) : new Zadania._2024.D09Z02(true);
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D10Z01(true) : new Zadania._2024.D10Z02(true);
                        break;
                    case 11:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D11Z01(true) : new Zadania._2024.D11Z02(true);
                        break;
                    case 13:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D13Z01(true) : new Zadania._2024.D13Z02(true);
                        break;
                    case 14:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D14Z01(true) : new Zadania._2024.D14Z02(true);
                        break;
                    case 15:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D15Z01(true) : new Zadania._2024.D15Z02(true);
                        break;
                    case 16:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D16Z01(true) : throw new NotImplementedException();
                        break;
                    case 17:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D17Z01(true) : new Zadania._2024.D17Z02(true);
                        break;
                    case 18:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D18Z01(true) : new Zadania._2024.D18Z02(true);
                        break;
                    case 20:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D20Z01(true) : throw new NotImplementedException();
                        break;
                    case 22:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D22Z01(true) : throw new NotImplementedException();
                        break;
                    case 23:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D23Z01(true) : new Zadania._2024.D23Z02(true);
                        break;
                    case 24:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D24Z01(true) : throw new NotImplementedException();
                        break;
                    case 25:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D25Z01(true) : throw new NotImplementedException();
                        break;
                }
                break;
            case 2025:
                switch(this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D01Z01(true) : new Zadania._2025.D01Z02(true);
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D02Z01(true) : new Zadania._2025.D02Z02(true);
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D03Z01(true) : new Zadania._2025.D03Z02(true);
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D04Z01(true) : new Zadania._2025.D04Z02(true);
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D05Z01(true) : new Zadania._2025.D05Z02(true);
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D06Z01(true) : new Zadania._2025.D06Z02(true);
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D07Z01(true) : new Zadania._2025.D07Z02(true);
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D08Z01(true) : new Zadania._2025.D08Z02(true);
                        break;
                    case 9:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D09Z01(true) : new Zadania._2025.D09Z02(true);
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D10Z01(true) : throw new NotImplementedException();
                        break;
                    case 11:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D11Z01(true) : new Zadania._2025.D11Z02(true);
                        break;
                    case 13:
                    case 14:
                    case 15:
                    case 16:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                    case 21:
                    case 22:
                    case 23:
                    case 24:
                    case 25:
                        throw new NotImplementedException();
                }
                break;
            case 2026:
                switch(this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D01Z01(true) : new Zadania._2026.D01Z02(true);
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D02Z01(true) : new Zadania._2026.D02Z02(true);
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D03Z01(true) : new Zadania._2026.D03Z02(true);
                        break;
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D07Z01(true) : throw new NotImplementedException();
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D08Z01(true) : throw new NotImplementedException();
                        break;
                    case 9:
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D10Z01(true) : throw new NotImplementedException();
                        break;
                    case 11:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D11Z01(true) : throw new NotImplementedException();
                        break;
                    case 12:
                    case 13:
                    case 14:
                    case 15:
                    case 16:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                    case 21:
                    case 22:
                    case 23:
                    case 24:
                    case 25:
                        throw new NotImplementedException();
                }
                break;
        }

        try
        {
            start = DateTimeOffset.Now.LocalDateTime;
            this.wykonajZadanie.RozwiazanieZadania();
            stop = DateTimeOffset.Now.LocalDateTime;
        }
        catch (NullReferenceException)
        {
            MessageBox.Show($"Wybrany dzień ({this._Dzien}) lub zadanie ({this._Zadanie}) zostały nie utworzone");
            return;
        }
        catch (Exception ex)
        {
            //
        }

        ts = new (stop.Ticks - start.Ticks);
        this.WynikTextBox.Text = $"Zadanie {this.DzienComboBox.SelectedItem.ToString()}/{this.ZadanieComboBox.SelectedItem.ToString()} rozwiązane w {ts.TotalMilliseconds} ms\r\nRozwiązanie: {this.wykonajZadanie.PokazRozwiazanie()}";
    }

    private void ZadanieButton_Click(object sender, EventArgs e)
    {
        this._Rok = Convert.ToInt32(this.RokComboBox.SelectedItem);
        this._Dzien = Convert.ToInt32(this.DzienComboBox.SelectedItem);
        this._Zadanie = this.ZadanieComboBox.SelectedIndex;
        DateTimeOffset start = DateTimeOffset.MinValue, stop = DateTimeOffset.MinValue;
        TimeSpan ts;

        switch (this._Rok)
        {
            case 2015:
                switch (this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D01Z01() : new Zadania._2015.D01Z02();
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D02Z01() : new Zadania._2015.D02Z02();
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D03Z01() : new Zadania._2015.D03Z02();
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D04Z01() : new Zadania._2015.D04Z02();
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D05Z01() : new Zadania._2015.D05Z02();
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D06Z01() : new Zadania._2015.D06Z02();
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D07Z01() : new Zadania._2015.D07Z01();
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D08Z01() : new Zadania._2015.D08Z02();
                        break;
                    case 9:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D09Z01() : new Zadania._2015.D09Z01();
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D10Z01() : throw new NotImplementedException();
                        break;
                    case 11:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D11Z01() : new Zadania._2015.D11Z01();
                        break;
                    case 12:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D12Z01() : new Zadania._2015.D12Z02();
                        break;
                    case 13:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D13Z01() : new Zadania._2015.D13Z02();
                        break;
                    case 14:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D14Z01() : new Zadania._2015.D14Z02();
                        break;
                    case 15:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D15Z01() : new Zadania._2015.D15Z02();
                        break;
                    case 16:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D16Z01() : new Zadania._2015.D16Z02();
                        break;
                    case 17:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D17Z01() : new Zadania._2015.D17Z02();
                        break;
                    case 18:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D18Z01() : new Zadania._2015.D18Z02();
                        break;
                    case 19:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D19Z01() : new Zadania._2015.D19Z02();
                        break;
                    case 20:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D20Z01() : new Zadania._2015.D20Z02();
                        break;
                    case 21:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D21Z01() : new Zadania._2015.D21Z02();
                        break;
                    case 22:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D22Z01(true) : new Zadania._2015.D22Z01(true);
                        break;
                    case 23:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D23Z01() : new Zadania._2015.D23Z01();
                        break;
                    case 25:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2015.D25Z01() : throw new NotImplementedException();
                        break;
                }
                break;
            case 2016:
                switch(this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D01Z01() : new Zadania._2016.D01Z02();
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D02Z01() : new Zadania._2016.D02Z02();
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D03Z01() : new Zadania._2016.D03Z02();
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D04Z01() : new Zadania._2016.D04Z02();
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D05Z01() : new Zadania._2016.D05Z02();
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D06Z01() : new Zadania._2016.D06Z02();
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D07Z01() : new Zadania._2016.D07Z02();
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D08Z01() : new Zadania._2016.D08Z01();
                        break;
                    case 9:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D09Z01() : new Zadania._2016.D09Z02();
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D10Z01() : new Zadania._2016.D10Z02();
                        break;
                    case 12:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D12Z01() : new Zadania._2016.D12Z02();
                        break;
                    case 13:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D13Z01() : new Zadania._2016.D13Z02();
                        break;
                    case 14:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D14Z01() : new Zadania._2016.D14Z02();
                        break;
                    case 15:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D15Z01() : new Zadania._2016.D15Z02();
                        break;
                    case 16:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D16Z01() : new Zadania._2016.D16Z02();
                        break;
                    case 17:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D17Z01() : new Zadania._2016.D17Z01();
                        break;
                    case 18:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D18Z01() : new Zadania._2016.D18Z02();
                        break;
                    case 19:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D19Z01() : new Zadania._2016.D19Z02();
                        break;
                    case 20:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D20Z01() : new Zadania._2016.D20Z02();
                        break;
                    case 21:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D21Z01() : new Zadania._2016.D21Z02();
                        break;
                    case 22:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D22Z01() : throw new NotImplementedException();
                        break;
                    case 23:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D23Z01() : new Zadania._2016.D23Z02();
                        break;
                    case 24:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D24Z01() : new Zadania._2016.D24Z02();
                        break;
                    case 25:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2016.D25Z01() : throw new NotImplementedException();
                        break;
                }
                break;
            case 2017:
                switch(this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D01Z01() : new Zadania._2017.D01Z02();
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D02Z01() : new Zadania._2017.D02Z02();
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D03Z01() : new Zadania._2017.D03Z02();
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D04Z01() : new Zadania._2017.D04Z02();
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D05Z01() : new Zadania._2017.D05Z02();
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D06Z01() : new Zadania._2017.D06Z02();
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D07Z01() : new Zadania._2017.D07Z02();
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D08Z01() : new Zadania._2017.D08Z02();
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D10Z01() : new Zadania._2017.D10Z01();
                        break;
                    case 12:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D12Z01() : new Zadania._2017.D12Z02();
                        break;
                    case 13:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D13Z01() : new Zadania._2017.D13Z02();
                        break;
                    case 15:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D15Z01() : new Zadania._2017.D15Z02();
                        break;
                    case 16:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D16Z01() : new Zadania._2017.D16Z01();
                        break;
                    case 17:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D17Z01() : new Zadania._2017.D17Z01();
                        break;
                    case 18:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D18Z01() : new Zadania._2017.D17Z01();
                        break;
                    case 19:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D19Z01() : new Zadania._2017.D19Z02();
                        break;
                    case 21:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D21Z01() : new Zadania._2017.D21Z02();
                        break;
                    case 22:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D22Z01() : new Zadania._2017.D22Z02();
                        break;
                    case 23:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2017.D23Z01() : new Zadania._2017.D23Z02();
                        break;
                }
                break;
            case 2024:
                switch (this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D01Z01() : new Zadania._2024.D01Z02();
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D02Z01() : new Zadania._2024.D02Z02();
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D03Z01() : new Zadania._2024.D03Z02();
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D04Z01() : new Zadania._2024.D04Z02();
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D05Z01() : new Zadania._2024.D05Z02();
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D06Z01() : throw new NotImplementedException();
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D07Z01() : new Zadania._2024.D07Z02();
                        break;
                    case 9:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D09Z01() : new Zadania._2024.D09Z02();
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D10Z01() : new Zadania._2024.D10Z02();
                        break;
                    case 11:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D11Z01() : new Zadania._2024.D11Z02();
                        break;
                    case 13:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D13Z01() : new Zadania._2024.D13Z02();
                        break;
                    case 14:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D14Z01() : new Zadania._2024.D14Z02();
                        break;
                    case 15:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D15Z01() : new Zadania._2024.D15Z02();
                        break;
                    case 16:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D16Z01() : throw new NotImplementedException();
                        break;
                    case 17:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D17Z01() : new Zadania._2024.D17Z02();
                        break;
                    case 18:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D18Z01() : new Zadania._2024.D18Z02();
                        break;
                    case 20:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D20Z01() : throw new NotImplementedException();
                        break;
                    case 22:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D22Z01() : throw new NotImplementedException();
                        break;
                    case 23:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D23Z01() : new Zadania._2024.D23Z02();
                        break;
                    case 24:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D24Z01() : throw new NotImplementedException();
                        break;
                    case 25:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2024.D25Z01() : throw new NotImplementedException();
                        break;
                }
                break;
            case 2025:
                switch(this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D01Z01() : new Zadania._2025.D01Z02();
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D02Z01() : new Zadania._2025.D02Z02();
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D03Z01() : new Zadania._2025.D03Z02();
                        break;
                    case 4:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D04Z01() : new Zadania._2025.D04Z02();
                        break;
                    case 5:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D05Z01() : new Zadania._2025.D05Z02();
                        break;
                    case 6:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D06Z01() : new Zadania._2025.D06Z02();
                        break;
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D07Z01() : new Zadania._2025.D07Z02();
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D08Z01() : new Zadania._2025.D08Z02();
                        break;
                    case 9:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D09Z01() : new Zadania._2025.D09Z02();
                        break;
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D10Z01() : throw new NotImplementedException();
                        break;
                    case 11:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2025.D11Z01() : new Zadania._2025.D11Z02();
                        break;
                    case 13:
                    case 14:
                    case 15:
                    case 16:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                    case 21:
                    case 22:
                    case 23:
                    case 24:
                    case 25:
                        throw new NotImplementedException();
                }
                break;
            case 2026:
                switch(this._Dzien)
                {
                    case 1:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D01Z01() : new Zadania._2026.D01Z02();
                        break;
                    case 2:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D02Z01() : new Zadania._2026.D02Z02();
                        break;
                    case 3:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D03Z01() : new Zadania._2026.D03Z02();
                        break;
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D07Z01() : throw new NotImplementedException();
                        break;
                    case 8:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D08Z01() : throw new NotImplementedException();
                        break;
                    case 9:
                    case 10:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D10Z01() : throw new NotImplementedException();
                        break;
                    case 11:
                        this.wykonajZadanie = this._Zadanie == 0 ? new Zadania._2026.D11Z01() : throw new NotImplementedException();
                        break;
                    case 12:
                    case 13:
                    case 14:
                    case 15:
                    case 16:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                    case 21:
                    case 22:
                    case 23:
                    case 24:
                    case 25:
                        throw new NotImplementedException();
                }
                break;
        }

        try
        {
            start = DateTimeOffset.Now.LocalDateTime;
            this.wykonajZadanie.RozwiazanieZadania();
            stop = DateTimeOffset.Now.LocalDateTime;
        }
        catch (NullReferenceException)
        {
            MessageBox.Show($"Wybrany dzień ({this._Dzien}) lub zadanie ({this._Zadanie}) zostały nie utworzone");
            return;
        }
        catch (Exception ex)
        {
            //
        }

        ts = new (stop.Ticks - start.Ticks);
        this.WynikTextBox.Text = $"Zadanie {this.DzienComboBox.SelectedItem.ToString()}/{this.ZadanieComboBox.SelectedItem.ToString()} rozwiązane w {ts.TotalMilliseconds} ms\r\nRozwiązanie: {this.wykonajZadanie.PokazRozwiazanie()}";
    }

    private record Ustawienia(ObecneZadanie ObecneZadanie);
    private record ObecneZadanie(int Rok, int Zadanie, int Dzien);
}