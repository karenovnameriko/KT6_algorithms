
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    // Задача 1. Linked List Reversal — разворачиваем ссылки узлов.
    static void Task1()
    {
        int[] values = { 1, 2, 3, 4, 5 };

        Node? head = BuildList(values);
        head = ReverseList(head);

        Console.Write("Задача 1: ");
        PrintList(head);
    }

    static Node? ReverseList(Node? head)
    {
        Node? previous = null;
        Node? current = head;

        while (current != null)
        {
            Node? next = current.Next;
            current.Next = previous;
            previous = current;
            current = next;
        }

        return previous;
    }

    // Задача 2. DSU — быстро проверяем связность станций.
    static void Task2()
    {
        int n = 5;

        int[][] operations =
        {
            new[] { 1, 1, 2 },
            new[] { 2, 1, 3 },
            new[] { 1, 2, 3 },
            new[] { 2, 1, 3 },
            new[] { 2, 4, 4 }
        };

        DSU dsu = new DSU(n);

        Console.WriteLine("Задача 2:");

        foreach (int[] operation in operations)
        {
            int type = operation[0];
            int u = operation[1];
            int v = operation[2];

            if (type == 1)
                dsu.Union(u - 1, v - 1);
            else
                Console.WriteLine(
                    dsu.Find(u - 1) == dsu.Find(v - 1) ? "YES" : "NO"
                );
        }
    }

    // Задача 3. Topological Sort + Min Heap —
    // находим лексикографически наименьший порядок этапов.
    static void Task3()
    {
        int n = 4;

        int[][] edges =
        {
            new[] { 1, 3 },
            new[] { 2, 3 },
            new[] { 3, 4 }
        };

        List<int>[] graph = new List<int>[n];
        int[] indegree = new int[n];

        for (int i = 0; i < n; i++)
            graph[i] = new List<int>();

        HashSet<long> used = new HashSet<long>();

        foreach (int[] edge in edges)
        {
            int a = edge[0] - 1;
            int b = edge[1] - 1;

            long key = (long)a * n + b;

            if (used.Add(key))
            {
                graph[a].Add(b);
                indegree[b]++;
            }
        }

        PriorityQueue<int, int> queue = new PriorityQueue<int, int>();

        for (int i = 0; i < n; i++)
        {
            if (indegree[i] == 0)
                queue.Enqueue(i, i);
        }

        List<int> result = new List<int>();

        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            result.Add(node + 1);

            foreach (int next in graph[node])
            {
                indegree[next]--;

                if (indegree[next] == 0)
                    queue.Enqueue(next, next);
            }
        }

        Console.WriteLine("Задача 3: " +
            (result.Count == n ? string.Join(" ", result) : "-1"));
    }

    // Задача 4. Reverse Nodes in K Groups —
    // разворачиваем полные группы узлов.
    static void Task4()
    {
        int[] values = { 1, 2, 3, 4, 5, 6, 7, 8 };
        int k = 3;

        Node? head = BuildList(values);
        head = ReverseGroups(head, k);

        Console.Write("Задача 4: ");
        PrintList(head);
    }

    static Node? ReverseGroups(Node? head, int k)
    {
        if (head == null || k <= 1)
            return head;

        Node dummy = new Node(0);
        dummy.Next = head;

        Node groupPrevious = dummy;

        while (true)
        {
            Node? kth = groupPrevious;

            for (int i = 0; i < k; i++)
            {
                kth = kth.Next;

                if (kth == null)
                    return dummy.Next;
            }

            Node? groupNext = kth.Next;
            Node? current = groupPrevious.Next;
            Node? previous = groupNext;

            for (int i = 0; i < k; i++)
            {
                Node? next = current!.Next;
                current.Next = previous;
                previous = current;
                current = next;
            }

            Node oldFirst = groupPrevious.Next!;
            groupPrevious.Next = kth;
            groupPrevious = oldFirst;
        }
    }

    // Задача 5. DSU with Parity —
    // проверяем совместимость требований о группах.
    static void Task5()
    {
        int n = 3;

        int[][] statements =
        {
            new[] { 1, 2, 1 },
            new[] { 2, 3, 0 },
            new[] { 1, 3, 0 },
            new[] { 1, 1, 0 }
        };

        ParityDSU dsu = new ParityDSU(n);
        bool possible = true;

        Console.WriteLine("Задача 5:");

        foreach (int[] statement in statements)
        {
            int u = statement[0] - 1;
            int v = statement[1] - 1;
            int relation = statement[2];

            if (possible && !dsu.Union(u, v, relation))
                possible = false;

            Console.WriteLine(possible ? "YES" : "NO");
        }
    }

    // Задача 6. Topological Sort + Min Heap —
    // восстанавливаем минимальный порядок букв.
    static void Task6()
    {
        string[] words =
        {
            "baa",
            "abcd",
            "abca",
            "cab",
            "cad"
        };

        int k = 4;

        bool[,] graph = new bool[26, 26];
        int[] indegree = new int[26];

        for (int i = 0; i < words.Length - 1; i++)
        {
            string first = words[i];
            string second = words[i + 1];

            int length = Math.Min(first.Length, second.Length);
            int position = 0;

            while (position < length &&
                   first[position] == second[position])
            {
                position++;
            }

            if (position == length)
            {
                if (first.Length > second.Length)
                {
                    Console.WriteLine("Задача 6: IMPOSSIBLE");
                    return;
                }

                continue;
            }

            int a = first[position] - 'a';
            int b = second[position] - 'a';

            if (!graph[a, b])
            {
                graph[a, b] = true;
                indegree[b]++;
            }
        }

        PriorityQueue<int, int> queue = new PriorityQueue<int, int>();

        for (int i = 0; i < k; i++)
        {
            if (indegree[i] == 0)
                queue.Enqueue(i, i);
        }

        string result = "";

        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            result += (char)('a' + node);

            for (int next = 0; next < k; next++)
            {
                if (graph[node, next])
                {
                    indegree[next]--;

                    if (indegree[next] == 0)
                        queue.Enqueue(next, next);
                }
            }
        }

        Console.WriteLine("Задача 6: " +
            (result.Length == k ? result : "IMPOSSIBLE"));
    }

    static Node? BuildList(int[] values)
    {
        Node? head = null;
        Node? tail = null;

        foreach (int value in values)
        {
            Node node = new Node(value);

            if (head == null)
            {
                head = node;
                tail = node;
            }
            else
            {
                tail!.Next = node;
                tail = node;
            }
        }

        return head;
    }

    static void PrintList(Node? head)
    {
        while (head != null)
        {
            Console.Write(head.Value + " ");
            head = head.Next;
        }

        Console.WriteLine();
    }
}

class Node
{
    public int Value;
    public Node? Next;

    public Node(int value)
    {
        Value = value;
    }
}

class DSU
{
    private int[] parent;
    private int[] size;

    public DSU(int n)
    {
        parent = new int[n];
        size = new int[n];

        for (int i = 0; i < n; i++)
        {
            parent[i] = i;
            size[i] = 1;
        }
    }

    public int Find(int x)
    {
        if (parent[x] != x)
            parent[x] = Find(parent[x]);

        return parent[x];
    }

    public void Union(int a, int b)
    {
        a = Find(a);
        b = Find(b);

        if (a == b)
            return;

        if (size[a] < size[b])
            (a, b) = (b, a);

        parent[b] = a;
        size[a] += size[b];
    }
}

class ParityDSU
{
    private int[] parent;
    private int[] size;
    private int[] parity;

    public ParityDSU(int n)
    {
        parent = new int[n];
        size = new int[n];
        parity = new int[n];

        for (int i = 0; i < n; i++)
        {
            parent[i] = i;
            size[i] = 1;
        }
    }

    public int Find(int x)
    {
        if (parent[x] != x)
        {
            int oldParent = parent[x];

            parent[x] = Find(oldParent);
            parity[x] ^= parity[oldParent];
        }

        return parent[x];
    }

    public bool Union(int u, int v, int relation)
    {
        int rootU = Find(u);
        int rootV = Find(v);

        if (rootU == rootV)
            return (parity[u] ^ parity[v]) == relation;

        if (size[rootU] < size[rootV])
            (rootU, rootV) = (rootV, rootU);

        parent[rootV] = rootU;
        parity[rootV] = parity[u] ^ parity[v] ^ relation;
        size[rootU] += size[rootV];

        return true;
    }
}
