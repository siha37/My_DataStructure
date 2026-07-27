namespace SIHA.DataStruct
{
    public class Leaf<T> where T : IComparable<T>
    {
        T data;
        public Leaf<T>? left;
        public Leaf<T>? right;

        public T Get => data;
        public T Set { set { data = value; } }

        public Leaf(T data)
        {
            this.data = data;
            left = null;
            right = null;
        }
    }

    public class BinarySearchTree<T> where T : IComparable<T>
    {
        public Leaf<T>? rootLeaf = null;

        public BinarySearchTree()
        {

        }
        public BinarySearchTree(params T[] datas)
        {

        }

        public void Add(T data)
        {
            if(rootLeaf == null)
            {
                rootLeaf = new Leaf<T>(data);
            }
            else
            {
                Leaf<T> newLeaf = new Leaf<T>(data);
                Leaf<T> nowLeaf = rootLeaf;

                while(true)
                {
                    // 음수 data가 작음 / 양수 data가 큼
                    int compare = data.CompareTo(nowLeaf.Get);

                    //좌측
                    if (compare < 0)
                    {
                        // 위치 탐색 완료
                        if (nowLeaf.left == null)
                        {
                            nowLeaf.left = newLeaf;
                            return;
                        }
                        // 다음 위치
                        else
                        {
                            nowLeaf = nowLeaf.left;
                        }
                    }
                    //우측
                    if (compare > 0)
                    {
                        // 위치 탐색 완료
                        if (nowLeaf.right == null)
                        {
                            nowLeaf.right = newLeaf;
                            return; 
                        }
                        // 다음 위치
                        else
                        {
                            nowLeaf = nowLeaf.right;
                        }
                    }
                }
                
            }
        }
    }
}
