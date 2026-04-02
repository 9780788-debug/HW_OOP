using System;
class CharMatrix
{
    private char[,] _data;
    public CharMatrix(int size)
    {
        _data = new char[size, size];
    }
    public void SetElement(int row, int col, char value)
    {
        _data[row, col] = value;
    }
    public int VowelCount
    {
        get
        {
            int count = 0;
            string vowels = "aeiouyAEIOUY";
            foreach (char c in _data)
            {
                if (vowels.Contains(c)) count++;
            }
            return count;
        }

    }
    public string this[int index]
    {
        get
        {
            string result = "";
            int n = _data.GetLength(0);

            for (int i = 0; i < n; i++)
            {
                if (index == 0) result += _data[i, i];
                else if (index == 1) result += _data[i, n - 1 - i];
            }
            return result;
        }
    }
}