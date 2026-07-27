using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIHA.DataStruct
{
    public class Node<T>
    {
        T data;
        public Node<T>? next;
        public Node<T>? prev;

        public Node(T _data)
        {
            data = _data;
            next = null;
            prev = null;
        }

        public T Get()
        {
            return data;
        }
        public void Set(T _data)
        {
            data = _data;
        }

    }

    public class Linked_List<T>
    {
        public Node<T>? head;
        public Node<T>? tail;

        public Linked_List()
        {
            head = null;
            tail = null;
        }

        public void AddFirst(T data)
        {
            Node<T>? temp = head;
            head = new Node<T>(data);
            if (temp != null)
            {
                head.next = temp;
                temp.prev = head;
            }

            if (tail == null)
                tail = head;

        }

        public void AddLast(T data)
        {
            if (head == null)
            {
                head = new Node<T>(data);
                tail = head;
            }
            else
            {
                Node<T>? temp = tail;
                tail = new Node<T>(data);
                if (temp != null)
                {
                    temp.next = tail;
                    tail.prev = temp;
                }
            }
        }

        public T RemoveFirst()
        {
            Node<T>? node = head;
            if (node == null)
            {
                throw new NullReferenceException();
            }
            head = node.next;
            if (head != null)
                head.prev = null;
            return node.Get();
        }
        public T RemoveLast()
        {
            Node<T>? node = tail;
            if (node == null)
            {
                throw new NullReferenceException();
            }
            tail = node.prev;

            if (tail != null)
                tail.next = null;
            else
            {
                head = null;
            }

            return node.Get();
        }

        public void Remove(Node<T> data)
        {
            Node<T>? prev = data.prev;
            Node<T>? next = data.next;

            if (head == data)
            {
                RemoveFirst();
                return;
            }
            if (tail == data)
            {
                RemoveLast();
                return;
            }

            if (prev != null && next != null)
            {
                prev.next = next;
                next.prev = prev;
            }
        }

        public void RemoveAt(int index)
        {
            Node<T>? node = head;
            for (int i = 0; i < index; i++)
            {
                if (node == null)
                    throw new NullReferenceException();
                node = node.next;
            }

            if (node != null)
                Remove(node);
        }
    }
}
