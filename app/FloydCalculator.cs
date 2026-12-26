using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace app
{

    public class FloydCalculator
    {
        public static int n;

        /* Реализация алгоритма Флойда для поиска кратчайших путей во взвешенном графе.
        * Входные данные:      а - матрица инцидентности взвешенного графа
        * Выходные данные:     симметричная матрица кратчайших расстояний между парами вершин
        * "Внешние" данные:    n - количество узлов графа
        */

        public FloydCalculator(int n) {}

        private static double[,] Floyd(double[,] a)
        {
            double[,] d = new double[n, n];
            d = (double[,])a.Clone();
            for (int i = 1; i <= n; i++)
                for (int j = 0; j <= n - 1; j++)
                    for (int k = 0; k <= n - 1; k++)
                        if (d[j, k] > d[j, i - 1] + d[i - 1, k])
                            d[j, k] = d[j, i - 1] + d[i - 1, k];
            return d;
        }

        public static double[,] FloydPublic(double[,] a)
        {
            return Floyd(a);
        }
    }
}
