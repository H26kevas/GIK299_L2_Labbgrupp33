namespace GIK299_L2_Labbgrupp33;

public class TemperaturAnalys
{
  //Spara temperaturen för varje dag i maj
  private double[] temperaturer = new double[31];

  //Fyller arrayen med slumpmässiga temperaturer
  public void SkapaTemperaturer()
  {
    Random slump = new Random();

    for (int i = 0; i < temperaturer.Length; i++)

    {
      temperaturer[i] = slump.Next(-5, 26);
    }
  }

  // Visar temperaturen för varje dag i maj
  public void VisaTemperaturer()
  {
    for (int i = 0; i < temperaturer.Length; i++)
    {
      Console.WriteLine("Dag " + (i + 1) + ": " + temperaturer[i] + " grader");
    }
  }

  // Beräknar medeltemperaturen för maj
  public void VisaMedeltemperatur()
  {
    double summa = 0;
    for (int i = 0; i < temperaturer.Length; i++)
    {
      summa += temperaturer[i];
    }

    double medel = summa / temperaturer.Length;

    Console.WriteLine("Medeltemperaturen i maj är:");
    Console.WriteLine(medel);
    Console.WriteLine("grader");
  }

  //Visar den högsta temperaturen i maj
  public void VisaHogstaTemperaturer()
  {
    double hogsta = temperaturer[0];

    // Hitta den högsta temperaturen
    for (int i = 0; i < temperaturer.Length; i++)
    {
      if (temperaturer[i] > hogsta)
      {
        hogsta = temperaturer[i];
      }
    }


    Console.WriteLine("Högsta temperaturen i Maj är: " + hogsta + " grader");
    Console.WriteLine("Temperaturen förekommer dessa dagar");

    // Visa alla dagar med den högsta temperaturen
    for (int i = 0; i < temperaturer.Length; i++)
    {
      if (temperaturer[i] == hogsta)
      {
        Console.WriteLine("Dag " + (i + 1));
      }

    }
  }

  // Visar den lägsta temperaturen i maj
  public void VisaLagstaTemperatur()

  {
    double lagsta = temperaturer[0];

    for (int i = 0; i < temperaturer.Length; i++)
    {
      if (temperaturer[i] < lagsta)
        lagsta = temperaturer[i];
    }

    Console.WriteLine("Lägsta temperaturen i maj är " + lagsta + " grader");

    for (int i = 0; i < temperaturer.Length; i++)
    {
      if (temperaturer[i] == lagsta)
      {
        Console.WriteLine("Dag " + (i + 1));

      }
    }
  }

  // Visar medianen för maj
  public void VisaMedian()
  {
    double[] sorteradeTemperaturer = new double[temperaturer.Length];

    for (int i = 0; i < temperaturer.Length; i++)
    {
      sorteradeTemperaturer[i] = temperaturer[i];
    }

    for (int i = 0; i < sorteradeTemperaturer.Length - 1; i++)
    {
      for (int j = i + 1; j < sorteradeTemperaturer.Length; j++)
      {
        if (sorteradeTemperaturer[i] > sorteradeTemperaturer[j])
        {
          double temp = sorteradeTemperaturer[i];
          sorteradeTemperaturer[i] = sorteradeTemperaturer[j];
          sorteradeTemperaturer[j] = temp;
        }
      }
    }

    int mitten = sorteradeTemperaturer.Length / 2;
    double median = sorteradeTemperaturer[mitten];

    Console.WriteLine("Median i maj är: " + median + " grader");
  }

  // Sorterar temperaturerna från lägst till högst
  public void VisaSorteradeTemperaturer()
  {
    double[] sorteradeTemperaturer = new double[temperaturer.Length];

    for (int i = 0; i < temperaturer.Length; i++)
    {
      sorteradeTemperaturer[i] = temperaturer[i];
    }

    for (int i = 0; i < sorteradeTemperaturer.Length - 1; i++)
    {
      for (int j = i + 1; j < sorteradeTemperaturer.Length; j++)
      {
        if (sorteradeTemperaturer[i] > sorteradeTemperaturer[j])
        {
          double temp = sorteradeTemperaturer[i];
          sorteradeTemperaturer[i] = sorteradeTemperaturer[j];
          sorteradeTemperaturer[j] = temp;
        }
      }
    }

    Console.WriteLine("Temperaturerna från lägst till högst:");

    for (int i = 0; i < sorteradeTemperaturer.Length; i++)

    {
      Console.WriteLine(sorteradeTemperaturer[i] + " grader");
    }
  }

  // Visar dagar med temperatur över ett valt värde
  public void FiltreraTemperaturer()
  {
    Console.Write("Ange en temperatur: ");
    double gräns = Convert.ToDouble(Console.ReadLine());

    for (int i = 0; i < temperaturer.Length; i++)
    {
      if (temperaturer[i] > gräns)
      {
        Console.WriteLine("Dag " + (i + 1) + ": " + temperaturer[i] + " grader");
      }
    }
  }

  // Visar temperaturen för en vald dag
  public void VisaValDag()
  {
    Console.Write("Ange en dag mellanm 1 oh 31: ");
    string inmatning = Console.ReadLine();
    int dag;

    if (int.TryParse(inmatning, out dag) && dag >= 1 && dag <= 31)
    {
      Console.WriteLine($"Dag {dag}: {temperaturer[dag - 1]} grader");
      if (dag > 1)
      {
        Console.WriteLine("Föregående dag: " + temperaturer[dag - 2] + " grader");
      }

      if (dag < 31)
      {
        Console.WriteLine("Nästa dag: " + temperaturer[dag] + " grader");
      }
    }
    else
    {
      Console.WriteLine("ogiltig dag. Ange ett nummer mellan 1 och 31.");
    }
  }

  // Visar den vanligaste temperaturen i maj 
  public void VisaVanligasteTemperaturer()
  {
    int flest = 0;

    for (int i = 0; i < temperaturer.Length; i++)
    {
      int antal = 0;

      for (int j = 0; j < temperaturer.Length; j++)
      {
        if (temperaturer[i] == temperaturer[j])
        {
          antal++;
        }
      }

      if (antal > flest)
      {
        flest = antal;
      }
    }

    if (flest == 1)
    {
      Console.WriteLine("Ingen temperatur upprepas.");
    }
    else
    {
      Console.WriteLine("Vanligaste temperaturen förekommer " + flest + " gånger:");

      for (int i = 0; i < temperaturer.Length; i++)
      {
        int antal = 0;

        for (int j = 0; j < temperaturer.Length; j++)
        {
          if (temperaturer[i] == temperaturer[j])
          {
            antal++;
          }
        }

        if (antal == flest)
        {
          bool redanVisad = false;

          for (int k = 0; k < i; k++)
          {
            if (temperaturer[k] == temperaturer[i])
            {
              redanVisad = true;
            }
          }

          if (!redanVisad)
          {
            Console.WriteLine(temperaturer[i] + " grader");
          }
        }
      }
    }
  }
}   