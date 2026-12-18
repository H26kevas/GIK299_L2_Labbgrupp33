namespace GIK299_L2_Labbgrupp33;

class Program
{
    static void Main(string[] args)
    {
        // Skapar ett objekt av klassen TemperaturAnalys
        TemperaturAnalys analys = new TemperaturAnalys();

        // Skapar och visar temperaturen för maj
        analys.SkapaTemperaturer();
        analys.VisaTemperaturer();
        analys.VisaMedeltemperatur();
        analys.VisaHogstaTemperaturer(); 
        analys.VisaLagstaTemperatur();
        analys.VisaMedian();
        analys.VisaSorteradeTemperaturer();
        analys.FiltreraTemperaturer();
        analys.VisaValDag();
    }
}    