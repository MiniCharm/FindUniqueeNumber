using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindUniqueeNumber
{
    public class TryAnArrow
    {
        //Lav en funktion, FirstUniqIterativ(int[] myArray), som finder den første forekomst af et heltal i et array, som er unik i arrayet.


        internal static int FirstUniqIterativ(int[] myArray) 
        {
            //Dictionarriet bruger tallet fra arrayet som en key, mens den laver en optælling.
            //Dvs.
            //Dictionarry<tal fra array,antal optræden af tallet>
            Dictionary<int, int> trytry = new Dictionary<int, int>();
            for (int i = 0; i < myArray.Length; i++)
            {
                //Tallet fra arrayet i index I gemmes som curentNuber.
                int currentNumber = myArray[i];

                //Hvis dictionarry indeholder key'en (curentNumber), bliver værdien talt en op.
                if (trytry.ContainsKey(currentNumber))
                {
                    trytry[currentNumber] += 1;
                }

                //Hvis den ikke indeholder key'en, vil værdien blive sat til 1.
                else
                {
                    trytry[currentNumber] = 1;
                }
            }

            for (int i = 0; i < myArray.Length; i++)
            {
                //Tallet fra arrayet i index I gemmes som curentNuber.
                int currentNumber = myArray[i];

                //Hvis currentNumber har en værdi på 1(og hermed kun fremtæder 1 gang i arrayet), vil den blive retuneret
                if (trytry[currentNumber] == 1)
                {
                    return currentNumber;
                }

            }
            return 0;
        }
    }
}
