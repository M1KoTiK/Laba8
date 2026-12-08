using System;

class Node<TKey, TValue>
{
    public TKey Key;
    public TValue Value;
    public Node<TKey, TValue> Next;

    public Node(TKey key, TValue value)
    {
        Key = key;
        Value = value;
        Next = null;
    }
}

class AssociativeArray<TKey, TValue>
{
    private Node<TKey, TValue>[] table;
    private int size;
    private int count;

    public AssociativeArray(int size = 10)
    {
        this.size = size;
        table = new Node<TKey, TValue>[size];
        count = 0;
    }

    public int Count
    {
        get { return count; }
    }

    private int HashFunc(TKey key)
    {
        return (key.GetHashCode() & int.MaxValue) % size;
    }

    public void Insert(TKey key, TValue value)
    {
        int h = HashFunc(key);
        Node<TKey, TValue> temp = table[h];

        if (temp == null)
        {
            table[h] = new Node<TKey, TValue>(key, value);
            count++;
            return;
        }

        while (true)
        {
            if (temp.Key.Equals(key))
            {
                temp.Value = value;
                return;
            }
            if (temp.Next == null)
            {
                break;
            }
            temp = temp.Next;
        }

        temp.Next = new Node<TKey, TValue>(key, value);
        count++;
    }

    public bool Find(TKey key, out TValue value)
    {
        Node<TKey, TValue> temp = table[HashFunc(key)];

        while (temp != null)
        {
            if (temp.Key.Equals(key))
            {
                value = temp.Value;
                return true;
            }
            temp = temp.Next;
        }

        value = default(TValue);
        return false;
    }

    public bool Contains(TKey key)
    {
        TValue value;
        return Find(key, out value);
    }

    public bool Remove(TKey key)
    {
        int h = HashFunc(key);
        Node<TKey, TValue> temp = table[h];
        Node<TKey, TValue> prev = null;

        while (temp != null)
        {
            if (temp.Key.Equals(key))
            {
                if (prev == null)
                {
                    table[h] = temp.Next;
                }
                else
                {
                    prev.Next = temp.Next;
                }
                count--;
                return true;
            }
            prev = temp;
            temp = temp.Next;
        }

        return false;
    }

    public void Display()
    {
        for (int i = 0; i < size; i++)
        {
            Node<TKey, TValue> temp = table[i];
            while (temp != null)
            {
                Console.Write("(" + temp.Key + ", " + temp.Value + ") ");
                temp = temp.Next;
            }
        }
        Console.WriteLine();
    }

    public void Trace()
    {
        for (int i = 0; i < size; i++)
        {
            Console.Write(i + " -> ");
            Node<TKey, TValue> temp = table[i];
            while (temp != null)
            {
                Console.Write("(" + temp.Key + ", " + temp.Value + ") ");
                temp = temp.Next;
            }
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        AssociativeArray<int, string> map = new AssociativeArray<int, string>(5);

        map.Insert(7, "семь");
        map.Insert(54, "пятьдесят четыре");
        map.Insert(20, "двадцать");
        map.Insert(1, "один");
        map.Insert(45, "сорок пять");
        map.Insert(32, "тридцать два");
        map.Insert(10, "десять");
        map.Insert(44, "сорок четыре");

        map.Insert(20, "новое значение");
        map.Insert(99, "один");

        Console.WriteLine("Элементов: " + map.Count);
        map.Display();
        map.Trace();

        string value;
        if (map.Find(20, out value))
        {
            Console.WriteLine("Ключ 20: " + value);
        }
        else
        {
            Console.WriteLine("Ключ 20 не найден");
        }

        Console.WriteLine("Содержит 5: " + map.Contains(5));

        Console.WriteLine("Удаление 54: " + map.Remove(54));
        Console.WriteLine("Удаление 54: " + map.Remove(54));
        Console.WriteLine("Элементов: " + map.Count);
        map.Trace();
    }
}