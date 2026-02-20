// 1.
List<string> fruits = new List<string>();

// 2.
fruits.Add("apple");
fruits.Add("banana");
fruits.Add("orange");

// 3. 
Console.WriteLine("Количество элементов: " + fruits.Count);

// 4. 
Console.WriteLine("Элементы списка:");
foreach (var item in fruits)
    Console.WriteLine(item);

// 5. 
fruits.Remove("banana");

// 6. 
Console.WriteLine(fruits.Contains("apple"));

// 7. 
List<string> Fruits2 = new List<string>(fruits);

// 8. 
fruits.Clear();

// 9. 
fruits.Insert(0, "grape");

// 10. 
fruits.Add("melon");
fruits.Add("kiwi");

if (fruits.Count > 1)
{
    string removed = fruits[1];
    fruits.RemoveAt(1);
    Console.WriteLine(removed);
}

// 11. 
Console.WriteLine(fruits.Count == 0);

// 12. 
fruits.Sort();

// 13. 
fruits.Reverse();

// 14. 
List<string> anotherList = new List<string> { "pear", "apple" };
fruits.AddRange(anotherList);

// 15. 
Console.WriteLine(fruits.IndexOf("apple"));

// 16. 
fruits.RemoveAll(x => x.Length > 5);

// 17. 
int countA = fruits.Count(x => x.StartsWith("a"));
Console.WriteLine(countA);

// 
fruits.Sort();
fruits.Reverse();

// 19. 
string result = string.Join(", ", fruits);
Console.WriteLine(result);











