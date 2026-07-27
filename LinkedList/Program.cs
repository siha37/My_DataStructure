using SIHA.DataStruct;

public class TestUnit : IComparable<TestUnit>
{
    public string unit_name;
    public int Id;
    public int level;

    public TestUnit()
    {
        unit_name = "";
        level = 1;
    }

    public TestUnit(int id,string unit_name, int level)
    {
        this.Id = id;
        this.unit_name = unit_name;
        this.level = level;
    }

    public int CompareTo(TestUnit? other)
    {
        return other == null ? throw new NullReferenceException() : this.Id - other.Id;
    }

    public static int operator +(TestUnit a,TestUnit b)
    {
        return a.Id + b.Id;
    }
    public static int operator -(TestUnit a,TestUnit b)
    {
        return a.Id - b.Id;
    }
}

public class Program
{
    static void Main(string[] args)
    {
        Linked_List<string> list = new Linked_List<string>();

        BinarySearchTree<TestUnit> tree  = new BinarySearchTree<TestUnit>();

        TestUnit a = new TestUnit(10, "A", 1);
        TestUnit b = new TestUnit(50, "E", 1);

        tree.Add(a);
        tree.Add(new TestUnit(15, "B", 1));
        tree.Add(new TestUnit(5,  "C", 1));
        tree.Add(new TestUnit(20, "D", 1));
        tree.Add(b);
        tree.Add(new TestUnit(23, "F", 1));
        tree.Add(a);

        foreach(var data in tree.In_order())
        {
            Console.WriteLine(data.unit_name + "_" + data.Id.ToString());
        }

        tree.Remove(a);
        tree.Remove(b);



        return;
    }
}