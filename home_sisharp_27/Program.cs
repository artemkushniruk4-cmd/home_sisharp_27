using System;

class Program
{
    static void Main()
    {
        // Тест Завдання 4: Стек (LIFO - Last In, First Out)
        Console.WriteLine("--- Тест Стека ---");
        MyStack<int> stack = new MyStack<int>();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        Console.WriteLine($"Peek (верхній елемент): {stack.Peek()}");
        Console.WriteLine($"Pop (видалили): {stack.Pop()}");         
        Console.WriteLine($"Кількість після Pop: {stack.Count}"); 

        // Тест Завдання 5: Черга (FIFO - First In, First Out)
        Console.WriteLine("\n--- Тест Черги ---");
        MyQueue<string> queue = new MyQueue<string>();
        queue.Enqueue("Перший");
        queue.Enqueue("Другий");
        queue.Enqueue("Третій");

        Console.WriteLine($"Peek (перший у черзі): {queue.Peek()}"); 
        Console.WriteLine($"Dequeue (видалили): {queue.Dequeue()}");  
        Console.WriteLine($"Кількість після Dequeue: {queue.Count}"); 
    }
}

// Завдання 4: Generic-клас Стек
public class MyStack<T>
{
    private T[] _items = new T[4];
    private int _size = 0;

    public int Count => _size;

    public void Push(T item)
    {
        if (_size == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[_size++] = item;
    }

    public T Pop()
    {
        if (_size == 0) throw new InvalidOperationException("Стек порожній");
        T item = _items[--_size];
        _items[_size] = default; 
        return item;
    }

    public T Peek()
    {
        if (_size == 0) throw new InvalidOperationException("Стек порожній");
        return _items[_size - 1];
    }
}

// Завдання 5: Generic-клас Черга
public class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _size = 0;

    public int Count => _size;

    public void Enqueue(T item)
    {
        if (_size == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[_size++] = item;
    }

    public T Dequeue()
    {
        if (_size == 0) throw new InvalidOperationException("Черга порожня");
        T item = _items[0];
        Array.Copy(_items, 1, _items, 0, _size - 1);
        _items[--_size] = default;
        return item;
    }

    public T Peek()
    {
        if (_size == 0) throw new InvalidOperationException("Черга порожня");
        return _items[0];
    }
}
