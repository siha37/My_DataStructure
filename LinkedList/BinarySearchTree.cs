using System.Numerics;

namespace SIHA.DataStruct
{
    public enum LeftDirection
    {
        RIGHT=0,LEFT,ROOT
    }

    public class Leaf<T> where T : IComparable<T>
    {
        T data;
        public Leaf<T>? parent;
        public Leaf<T>? left;
        public Leaf<T>? right;
        public LeftDirection dirType;

        public T Get => data;
        public T Set { set { data = value; } }

        public Leaf(T data)
        {
            this.data = data;
            parent = null;
            left = null;
            right = null;
            dirType = LeftDirection.ROOT;
        }
    }

    public class BinarySearchTree<T> where T : IComparable<T>
    {
        public Leaf<T>? rootLeaf = null;

        private int count;
        public int Count => Count;

        public BinarySearchTree()
        {
            count = 0;
        }
        public BinarySearchTree(params T[] datas)
        {
            count = 0;
            foreach(T data in datas)
            {
                Add(data);
            }
        }

        public void Add(T data)
        {
            if(rootLeaf == null)
            {
                rootLeaf = new Leaf<T>(data);
                rootLeaf.dirType = LeftDirection.ROOT;
                count++;
            }
            else
            {
                Leaf<T> newLeaf = new Leaf<T>(data);
                Leaf<T> nowLeaf = rootLeaf;

                while(true)
                {
                    // 음수 data가 작음 / 양수 data가 큼
                    int compare = data.CompareTo(nowLeaf.Get);
                    if(compare == 0)
                    {
                        return;
                    }
                    //좌측
                    else if (compare < 0)
                    {
                        // 위치 탐색 완료
                        if (nowLeaf.left == null)
                        {
                            nowLeaf.left = newLeaf;
                            newLeaf.parent = nowLeaf;
                            newLeaf.dirType = LeftDirection.LEFT;
                            count++;
                            return;
                        }
                        // 다음 위치
                        else
                        {
                            nowLeaf = nowLeaf.left;
                        }
                    }
                    //우측
                    else if (compare > 0)
                    {
                        // 위치 탐색 완료
                        if (nowLeaf.right == null)
                        {
                            nowLeaf.right = newLeaf;
                            newLeaf.parent = nowLeaf;
                            newLeaf.dirType = LeftDirection.RIGHT;
                            count++;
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

        public void Remove(T data)
        {
            Leaf<T>? target = Search(data);
            Remove(target);
        }
        public void Remove(Leaf<T>? target)
        {
            if (target == null)
                throw new NullReferenceException();
            // 자식노드 없을 때
            else if (target.left == null && target.right == null)
            {
                if (target.parent == null)
                {
                    rootLeaf = null;
                    return;
                }
                switch (target.dirType)
                {
                    case LeftDirection.RIGHT:
                        target.parent.right = null;
                        break;
                    case LeftDirection.LEFT:
                        target.parent.left = null;
                        break;
                }
            }
            // 자식이 2일 때
            else if (target.left != null && target.right != null)
            {
                Leaf<T>? right;
                right = RightSmall(target);
                if (right == null)
                    throw new NullReferenceException();


                target.Set = right.Get;
                Remove(right);
            }
            // 자식이 하나일때
            else
            {
                Leaf<T>? child = target.left != null ? target.left : target.right;

                if(child != null)
                {
                    if(target.parent == null)
                    {
                        rootLeaf = child;
                        child.parent = null;
                        child.dirType = LeftDirection.ROOT;
                    }
                    else
                    {
                        child.parent = target.parent;
                        child.dirType = target.dirType;
                        switch(target.dirType)
                        {
                            case LeftDirection.RIGHT:
                                target.parent.right = child;
                                break;
                            case LeftDirection.LEFT:
                                target.parent.left = child;
                                break;
                        }
                    }
                }
            }
        }

        public void Clear()
        {
            rootLeaf = null;
            count = 0;
        }

        public Leaf<T>? Find(T data)
        {
            try
            {
                return Search(data);
            }
            catch (NullReferenceException)
            {
                return null;
            }
        }

        public IEnumerable<T> In_order()
        {
            return In_orderTravel(rootLeaf);
        }

        public IEnumerable<T> In_orderTravel(Leaf<T> nowLeaf)
        {
            if (nowLeaf == null)
                yield break;
            foreach(T leaf in In_orderTravel(nowLeaf.left))
                yield return leaf;

            yield return nowLeaf.Get;

            foreach(T leaf in In_orderTravel(nowLeaf.right))
                yield return leaf;
        }

        private Leaf<T>? Search(T data)
        {
            Leaf<T>? target = rootLeaf;

            if (target == null)
            {
                throw new NullReferenceException();
            }
            while(true)
            {
                if (target == null)
                    return null;

                int Compare = data.CompareTo(target.Get);

                if (Compare == 0)
                    return target;
                else if(Compare < 0)
                {
                    target = target.left;
                }
                else if(Compare > 0)
                {
                    target = target.right;
                }
            }
        }
        private Leaf<T>? LeftBig(Leaf<T> target)
        {
            
            Leaf<T>? anwser = target.left;
            if (anwser == null)
                return null;
            while(true)
            {
                if (anwser.right == null)
                    break;
                anwser = anwser.right;
            }
            return anwser;
        }

        private Leaf<T>? RightSmall(Leaf<T> target)
        {
            Leaf<T>? anwser = target.right;
            if (anwser == null)
                return null;
            while (true)
            {
                if (anwser.left == null)
                    break;
                anwser = anwser.left;
            }
            return anwser;
        }
    }
}
