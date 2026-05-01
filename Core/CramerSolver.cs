using PeterO.Numbers;

namespace CompMath4.Math
{
    public static class CramerSolver
    {
        public static EDecimal[] Solve(EDecimal[,] matrix, EDecimal[] constants)
        {
            int n = constants.Length;
            EDecimal mainDet = GetDeterminant(matrix);

            if (mainDet.Abs().CompareTo(0) == 0)
                throw new Exception("Система не имеет однозначного решения т.к. определитель равен 0");

            EDecimal[] results = new EDecimal[n];

            for (int i = 0; i < n; i++)
            {
                EDecimal[,] tempMatrix = (EDecimal[,])matrix.Clone();

                for (int j = 0; j < n; j++)
                {
                    tempMatrix[j, i] = constants[j];
                }

                EDecimal tempDeterminant = GetDeterminant(tempMatrix);
                results[i] = tempDeterminant.Divide(mainDet, EContext.Decimal128);
            }

            return results;
        }

        public static EDecimal GetDeterminant(EDecimal[,] matrix)
        {
            int size = matrix.GetLength(0);
            if (size == 1) return matrix[0, 0];
            if (size == 2) return matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];

            EDecimal det = 0;
            for (int i = 0; i < size; i++)
            {
                det += (i % 2 == 0 ? 1 : -1) * matrix[0, i] * GetDeterminant(GetMinor(matrix, 0, i));
            }
            return det;
        }

        private static EDecimal[,] GetMinor(EDecimal[,] matrix, int rowToRemove, int colToRemove)
        {
            int size = matrix.GetLength(0);
            EDecimal[,] minor = new EDecimal[size - 1, size - 1];
            int mRow = 0;
            for (int i = 0; i < size; i++)
            {
                if (i == rowToRemove) continue;
                int mCol = 0;
                for (int j = 0; j < size; j++)
                {
                    if (j == colToRemove) continue;
                    minor[mRow, mCol] = matrix[i, j];
                    mCol++;
                }
                mRow++;
            }
            return minor;
        }
    }
}