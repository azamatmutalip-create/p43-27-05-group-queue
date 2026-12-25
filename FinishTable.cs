static class FinishTable
{
    // На какой минуте освободилась каждая команда: ключ — номер команды,
    // значение — минута, когда закончилась её последняя попытка.
    // Попытки идут подряд с нулевой минуты, каждая занимает length минут.
    public static Dictionary<int, int> FinishTimes(List<int> attempts, int length)
    {
        Dictionary<int, int> finish = new Dictionary<int, int>();
        int time = 0;

        foreach (int team in attempts)
        {
            time += length;
            finish[team] = time;       // у повторной попытки значение перезапишется на более позднее
        }

        return finish;
    }
}