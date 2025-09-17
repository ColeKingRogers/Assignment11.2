namespace Assignment11._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StockMarket(new int[] { 7, 1,2,3,4,5,6 });
            LinkedList list = new LinkedList();
            list.AddLast(1);
            list.AddLast(2);
            list.AddLast(3);
            list.AddLast(4);
            list.AddLast(5);
            list.PrintList();
            list.Reverse();
            list.PrintList();
        }
        static void StockMarket(int[] week)
        {
            int maxProfit = 0;
            for (int i = 0; i <= week.Length - 1; i++)
            {
                for (int j = i + 1; j < week.Length; j++)
                {
                    if (week[j] > week[i] && week[j] - week[i] > maxProfit)
                    {
                        maxProfit = week[j] - week[i];
                    }
                }
            }
            Console.WriteLine(maxProfit);
        }
    }
}
