namespace Задача3;

public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList()
    {
        _buffer = new T[4];
        _capacity = 4;
        _size = 0;
    }

    public MyList(int cap)
    {
        if (cap < 0)
            throw new ArgumentOutOfRangeException(nameof(cap));

        _buffer = new T[cap];
        _capacity = cap;
        _size = 0;
    }

    public int Size
    {
        get { return _size; }
    }

    public int Capacity
    {
        get { return _capacity; }
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));

            if (value < _size)
                throw new ArgumentException("Новый Capacity меньше текущего Size");

            if (value == _capacity)
                return;

            T[] newBuffer = new T[value];

            for (int i = 0; i < _size; i++)
                newBuffer[i] = _buffer[i];

            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size >= _capacity)
        {
            int newCapacity = _capacity > 0 ? _capacity * 2 : 4;
            T[] newBuffer = new T[newCapacity];

            for (int i = 0; i < _size; i++)
                newBuffer[i] = _buffer[i];

            _buffer = newBuffer;
            _capacity = newCapacity;
        }

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        if (idx < 0 || idx >= _size)
            throw new ArgumentOutOfRangeException(nameof(idx));

        for (int i = idx; i < _size - 1; i++)
            _buffer[i] = _buffer[i + 1];

        _size--;
        _buffer[_size] = default;
    }

    public T this[int idx]
    {
        get
        {
            if (idx < 0 || idx >= _size)
                throw new ArgumentOutOfRangeException(nameof(idx));

            return _buffer[idx];
        }
        set
        {
            if (idx < 0 || idx >= _size)
                throw new ArgumentOutOfRangeException(nameof(idx));

            _buffer[idx] = value;
        }
    }
}
