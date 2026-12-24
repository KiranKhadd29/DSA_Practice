using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_Fundamental
{
    class LinearSerachForNotation
    {
        public int Search(int[] arr, int n, int x)
        {
            for (int i = 0; i < n; i++)
                if (arr[i] == x)
                    return i;
            return -1;
        }
    }
}
