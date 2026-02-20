List<int> numbers = new List<int>();
Random rand = new Random();


for (int i = 0; i < 10; i++)
{
    numbers.Add(rand.Next(1, 101));
}


foreach (int num in numbers)
{
    Console.WriteLine(num);
}
