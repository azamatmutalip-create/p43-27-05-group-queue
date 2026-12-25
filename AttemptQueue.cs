static class AttemptQueue
{
    // Номера команд в порядке всех попыток.
    // Команда из failFirst с первой попытки не объясняет код и встаёт в конец очереди.
    // Исходные списки не меняются.
    public static List<int> DefenseOrder(List<int> teams, List<int> failFirst)
    {
        Queue<int> queue = new Queue<int>(teams);          // копия: teams не меняется
        List<int> pending = new List<int>(failFirst);      // копия: кто ещё не провалил первую попытку
        List<int> order = new List<int>();

        while (queue.Count > 0)
        {
            int team = queue.Dequeue();
            order.Add(team);

            if (pending.Contains(team))
            {
                pending.Remove(team);                      // первая попытка провалена, вторая будет успешной
                queue.Enqueue(team);                       // встаёт в конец очереди
            }
        }

        return order;
    }
}