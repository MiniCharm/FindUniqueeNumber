using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FindUniqueeNumber
{

    //Lav en funktion, FirstUniqIterativ(int[] myArray), som finder den første forekomst af et heltal i et array, som er unik i arrayet.
    public class Fistunique
    {
        internal static int FirstUniqIterativ(int[] myArray)
        {
            List<int> uniqueNumbers = new List<int>();
            int n = myArray.Length;
            for (int i = 0; i <= n - 1; i++)
            {
                int currentElement = myArray[i];
                int j = i - 1;
                while (j >= 0 && myArray[j] > currentElement)
                {
                    myArray[j + 1] = myArray[j];
                    j = j - 1;
                }
                myArray[j + 1] = currentElement;
            }

            for (int i = 0; i < n-2; i++)
            {
                if (myArray[i] == myArray[i + 1]) 
                {
                    continue;
                }
                else if (myArray[i+1] != myArray[i + 2])
                {
                    //uniqueNumbers.Add(myArray[+1]);
                    return myArray[i + 1];
                }
            }
            //return uniqueNumbers[0];
            return 0;
        }
    }
}
