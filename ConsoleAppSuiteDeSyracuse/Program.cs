using System;
using System.Collections.Generic;

namespace ConsoleAppSuiteDeSyracuse
{
  internal class Program
  {
    static void Main()
    {
      Action<string> display = Console.WriteLine;
      Action<string> displayNoReturn = Console.Write;
      display("Bienvenue dans le programme de la suite de Syracuse !");
      const int startNumber = 1;
      const int endNumber = 113_382; // out of memory starting at 113_383
      //for (int i = startNumber; i <= endNumber; i++)
      //{
      //  display($"Nombre d'étapes pour atteindre 1 : {Syracuse(i)}");
      //}

      for (int i = startNumber; i <= endNumber; i++)
      {
        displayNoReturn($"Nombre {i} Nb d'étapes pour atteindre 1 : {SyracuseListOfNumbers(i).Count} avec : ");
        display(string.Join(", ", SyracuseListOfNumbers(i)));
      }

      display("Appuyez sur une touche pour quitter...");
      Console.ReadLine();
    }

    private static int Syracuse(int number)
    {
      int count = 0;
      while (number != 1)
      {
        if (number % 2 == 0)
        {
          number /= 2;
        }
        else
        {
          number = (3 * number) + 1;
        }

        count++;
      }

      return count;
    }

    private static List<int> SyracuseListOfNumbers(int number)
    {
      var numbers = new List<int>();
      while (number != 1)
      {
        numbers.Add(number);
        if (number % 2 == 0)
        {
          number /= 2;
        }
        else
        {
          number = (3 * number) + 1;
        }
      }

      numbers.Add(number);
      return numbers;
    }
  }
}
