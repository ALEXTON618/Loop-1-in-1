for (int hour = 0; hour <= 23; hour++)
{
    for (int minute = 0; minute <= 59; minute++)
    {
        if (hour < 10)
        {
            if (minute < 10)
            {
                Console.WriteLine($"0{hour}:0{minute}");
            }
            else
            {
                Console.WriteLine($"0{hour}:{minute}");
            }
        }
        else
        {
            if (minute < 10)
            {
                Console.WriteLine($"{hour}:0{minute}");
            }
            else
            {
                Console.WriteLine($"{hour}:{minute}");
            }
        }
    }
}