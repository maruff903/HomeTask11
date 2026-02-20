
List<string> words = new List<string>{ "hello ", "world ", "!" };
string concat = "";
foreach (var word in words)
{
    concat+=word;
}

Console.WriteLine("The concatenated string is: " + concat);
