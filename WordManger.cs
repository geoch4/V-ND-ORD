using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VÄND_ORD
{
    public class WordManger
    {
        public class WordManager
        {
            // Metod som tar en lista av ord och returnerar en ny lista i omvänd ordning
            public List<string> ReverseWords(List<string> words)
            {
                var reversedList = new List<string>(words); // Skapar en kopia av listan
                reversedList.Reverse();                     // Vänder på ordningen i kopian
                return reversedList;                        // Returnerar den nya listan
            }
        }
    }
}
