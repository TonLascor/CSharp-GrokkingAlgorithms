using System;
using System.Collections.Generic;
using System.Text;

namespace GrokkingAlgorithms.Algorithms;

public class BinarySearch
{
    public static void Execute()
    {
        Algorithm([1, 3, 5, 7, 9], 3);

    }

    public static int Algorithm(List<int> list, int item)
    {
        int low = 0;//como minha lista é ordenada e sempre comeca com um numero maior que 0, o menor é 0
        int high = list.Count - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            int guess = list[mid];

            if (guess == item)
                return mid;

            if (guess > item)
                high = mid - 1;
            else
                low = mid + 1;
        }

        return -1;
    }

}
