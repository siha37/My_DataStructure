using SIHA.DataStruct;

public class Program
{
    static void Main(string[] args)
    {
        Linked_List<string> list = new Linked_List<string>();

        list.AddFirst("dd");
        list.AddFirst("aa");
        list.AddFirst("cc");
        list.AddFirst("ff");

        list.AddLast("a");
        list.AddLast("b");
        list.AddLast("c");
        list.AddLast("d");

        BinarySearchTree<int> tree  = new BinarySearchTree<int>();
        tree.Add(1);
        tree.Add(5);
        tree.Add(8);
        tree.Add(2);
        tree.Add(4);
    }
}