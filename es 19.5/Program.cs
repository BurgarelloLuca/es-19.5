namespace es_19._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
          List<int> numbers = new() { 1, 2, 3, 4, 5, 6, 7 ,8 , 9, 10 };
          for(int i = 0;i< numbers.Count; i++)
          {
                if (numbers[i] % 2 == 1)
                {
                    numbers.RemoveAt(i);
                    
                }
          }
          foreach (var number in numbers)
          {
                Console.WriteLine(number);
            }
        }
    }
}
