using System.Collections.Generic;
using UnityEngine;

public class Rnd
{
    public static void SetSeed(int seed)
    {
        UnityEngine.Random.InitState(seed);
    }

    /// <summary>
    /// Возвращает true если событие произошло
    /// </summary>
    /// <param name="truePropability">Вероятность события, значение между 0 и 1 (100%)</param>
    /// <returns></returns>
    public static bool Boolean(float truePropability)
    {
        return Float(0, 1) < truePropability;
    }

    public static bool Boolean()
    {
        return UnityEngine.Random.Range(0, 2) == 1;
    }

    public static E Element<E>(List<E> list)
    {
        return list[Int(0, list.Count - 1)];
    }

    public static int Int(int mininclusive, int maxInclusive)
    {
        return UnityEngine.Random.Range(mininclusive, maxInclusive + 1);
    }

    public static float Float(float mininclusive, float maxinclusive)
    {
        return UnityEngine.Random.Range(mininclusive, maxinclusive);
    }

    /// <summary>
    /// Random sequence (from 0 to size-1)
    /// </summary>
    /// <param name="size"></param>
    /// <returns></returns>
    public static int[] ListIntegerSequence(int size)
    {
        List<int> list = new List<int>(size);
        for (int index = 0; index < size; index++)
        {
            list.Add(index);
        }
        return GetShuffle(list);
    }

    public static T[] GetShuffle<T>(IEnumerable<T> sourceCollection)
    {
        // 1. Создаем новый массив на основе входящих данных, чтобы не портить оригинал
        T[] newArray = new List<T>(sourceCollection).ToArray();

        int n = newArray.Length;
        while (n > 1)
        {
            n--;
            // В Unity Random.Range для int исключает верхнюю границу, поэтому (n + 1)
            int k = Int(0, n);

            // Меняем элементы местами в новом массиве
            (newArray[k], newArray[n]) = (newArray[n], newArray[k]);
        }

        // 2. Возвращаем новый перемешанный массив
        return newArray;
    }
}
