Stack<string> stack = new Stack<string>();
int n = new Random().Next(3, 10);
for (int i = 0; i < n; i++)
{
    Console.WriteLine("Введите название книги и количество страниц");
    string g = (Console.ReadLine()!);
    stack.Push(g);
}
Console.WriteLine();
Console.WriteLine("Каталог книг:");
foreach  (string i in stack) Console.WriteLine(i);
Console.WriteLine();
int s = 0;
foreach (string i in stack) s += 1;
Console.WriteLine("Общее количество книг: "+s);
