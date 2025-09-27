class Program
{
    static void Main()
    {
        int sum;
        Console.WriteLine("Введите сумму для снятия:");
        sum = Convert.ToInt32(Console.ReadLine());

        int[] notes = { 5000, 2000, 1000, 500, 200, 100 };

        if (sum > 150000)
        {
            Console.WriteLine("Банкомат не может выдать более 150 000 рублей");
            return;
        }

        if (sum % 100 != 0)
        {
            Console.WriteLine("Банкомат не может выдать данную сумму. Измените ее");
            return;
        }

        int remaining = sum;

        foreach (int note in notes)
        {
            if (remaining >= note)
            {
                int count = remaining / note;
                remaining -= note * count;
                Console.WriteLine(count + " банкнот по " + note);
            }
        }

        if (remaining > 0)
        {
            Console.WriteLine("Невозможно выдать сумму доступными купюрами");
        }
    }
}