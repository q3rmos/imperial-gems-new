using System.Collections.Concurrent;

public class LoginRateLimiter
{
    private const int MAX_ATTEMPTS = 5;

    private static readonly TimeSpan WINDOW = TimeSpan.FromSeconds(60);

    private readonly ConcurrentDictionary<string, ConcurrentQueue<DateTime>> _attempts =
        new ConcurrentDictionary<string, ConcurrentQueue<DateTime>>();

    public void RegisterFail(string ip)
    {
        var queue = _attempts.GetOrAdd(ip, _ => new ConcurrentQueue<DateTime>());

        queue.Enqueue(DateTime.UtcNow);

        CleanupQueue(ip, queue);
    }

    public void Clear(string ip)
    {
        _attempts.TryRemove(ip, out _);
    }

    public bool IsBlocked(string ip)
    {
        if (!_attempts.TryGetValue(ip, out var queue))
        {
            return false;
        }

        CleanupQueue(ip, queue);

        return queue.Count >= MAX_ATTEMPTS;
    }

    private void CleanupQueue(string ip, ConcurrentQueue<DateTime> queue)
    {
        var threshold = DateTime.UtcNow - WINDOW;

        while (queue.TryPeek(out var ts))
        {
            if (ts >= threshold)
                break;

            queue.TryDequeue(out _);
        }

        if (queue.IsEmpty)
        {
            _attempts.TryRemove(ip, out _);
        }
    }
}