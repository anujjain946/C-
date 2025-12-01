using System.IO;

string path = "data.txt";

File.WriteAllText(path, "Hello from C# File Handling!");

string content = File.ReadAllText(path);
Console.WriteLine("File Content:");
Console.WriteLine(content);
