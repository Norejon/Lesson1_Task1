public class LimitedCache<TKey, TValue> where TKey : notnull
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, TValue> _cache = new();
    private readonly LinkedList<TKey> _order = new();
    private readonly Dictionary<TKey, LinkedListNode<TKey>> _nodeMap = new();

    public LimitedCache(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than zero.");
        _capacity = capacity;
    }

    public void Add(TKey key, TValue value)
    {
        if (_cache.ContainsKey(key))
        {
            _cache[key] = value;

            var node = _nodeMap[key];
            _order.Remove(node);
            _order.AddLast(node);
            return;
        }

        if (_cache.Count >= _capacity)
        {
            var oldestNode = _order.First;
            if (oldestNode != null)
            {
                _order.RemoveFirst();
                _cache.Remove(oldestNode.Value);
                _nodeMap.Remove(oldestNode.Value);
            }
        }

        var newNode = _order.AddLast(key);
        _cache[key] = value;
        _nodeMap[key] = newNode;
    }

    public bool TryGet(TKey key, out TValue value)
    {
        return _cache.TryGetValue(key, out value!);
    }
}