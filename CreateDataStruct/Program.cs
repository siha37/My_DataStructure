class List<T> : Object
{
    private T[] arr = new T[5];
    private int endPoint = -1;
    public int Count => endPoint + 1;

    public List()
    {

    }
    public List(params T[] values)
    {
        if (values == null)
            return;
        while (arr.Length < values.Length)
            SizeUp();

        Array.Copy(values, arr, values.Length);
        endPoint = values.Length - 1;
    }

    public void Add(T value)
    {
        if (arr.Length - 1 == endPoint)
            SizeUp();
        arr[++endPoint] = value;
    }

    public void Remove(int index)
    {
        if (index < 0 || endPoint < index)
            return;
        for(int i=index+1;i<=endPoint;i++)
        {
            arr[i - 1] = arr[i];
        }
        endPoint--;
    }

    private void SizeUp()
    {
        int size = arr.Length;
        Array.Resize(ref arr, size * 2);
    }

    public void Clear()
    {
        Array.Clear(arr, 0,arr.Length);
        Array.Resize(ref arr, 5);
        endPoint = -1;
    }

    public bool Contains(T value)
    {
        for (int i = 0; i <= endPoint; i++)
        {
            if (EqualityComparer<T>.Default.Equals(value, arr[i]))
                return true;
        }
        return false;
    }

    public int IndexOf(T value)
    {
        for (int i = 0; i <= endPoint; i++)
        {
            if (EqualityComparer<T>.Default.Equals(value, arr[i]))
                return i;
        }
        return -1;
    }

    public T this[int i]
    {
        get 
        {
            if (i < 0 || i > endPoint) throw new IndexOutOfRangeException();
            return arr[i];
        }
        set
        {
            if (i < 0 || i > endPoint) throw new IndexOutOfRangeException();
            if (endPoint+1 > i)
                arr[i] = value;
        }
    }
}

class Program
{

    static void Main(string[] args)
    {
        List<int> testList = new List<int>(100,200,300,400);

        testList.Add(1);

        bool isIn = testList.Contains(1);

        testList.Add(2);
        testList.Add(3);
        testList.Add(4);
        testList.Add(5);
        testList.Add(6);
        testList.Add(7);
        testList.Add(8);
        testList.Add(9);

        testList.Remove(3);
        testList.Remove(5);
        testList.Remove(7);

        testList.Clear();
    }
}