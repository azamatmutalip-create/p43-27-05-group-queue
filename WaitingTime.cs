static class WaitingTime
{
    // На какой минуте закончила последняя команда. Если команд нет — 0.
    // Преподаватель принимает команды в порядке прихода; если никого нет, ждёт следующую.
    public static int LastFinish(List<int> arrivals, int length)
    {
        int free = 0;                                  // минута, когда преподаватель освободится

        foreach (int arrival in arrivals)
        {
            int start = Math.Max(free, arrival);       // начало защиты: не раньше прихода и не раньше освобождения
            free = start + length;
        }

        return free;
    }

    // Сколько минут ждала начала защиты та команда, которая ждала дольше всех.
    public static int LongestWait(List<int> arrivals, int length)
    {
        int free = 0;
        int longest = 0;

        foreach (int arrival in arrivals)
        {
            int start = Math.Max(free, arrival);
            int wait = start - arrival;                // сколько команда простояла до начала
            if (wait > longest)
                longest = wait;
            free = start + length;
        }

        return longest;
    }
}