namespace _2015;

using System;
using System.IO;

public class DayOne
{
   static string path = Path.Combine(AppContext.BaseDirectory, "input.txt");
   static string input = File.ReadAllText(path);
   
   public static int PartOne()
   {
      var floor = 0;
      var direction = new Dictionary<char, int>();
      direction.Add('(', 1);
      direction.Add(')', -1);

      foreach (var c in input)
      {
         floor += direction[c];
      }

      return floor;
   }
   
   public static int PartTwo()
   {
      var floor = 0;
      var direction = new Dictionary<char, int>();
      direction.Add('(', 1);
      direction.Add(')', -1);

      for (var i = 0; i < input.Length; i++)
      {
         floor += direction[input[i]];
         
         if (floor < 0)
            return i + 1;
      }

      return 0;
   }

}