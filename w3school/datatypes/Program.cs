using System;

class Program
{
    static void Main()
    {
        // Integer Types
        byte b = 255;
        sbyte sb = -100;
        short s = 32000;
        ushort us = 65000;
        int i = 2147483647;
        uint ui = 4294967295;
        long l = 9223372036854775807;
        ulong ul = 18446744073709551615;

        // Floating Point Types
        float f = 10.5f;
        double d = 99.99;
        decimal dm = 1000.50m;

        // Character & Boolean
        char ch = 'A';
        bool isActive = true;

        // String
        string name = "Anuj";

        // Print All Values
        Console.WriteLine("---- INTEGER TYPES ----");
        Console.WriteLine("byte: " + b);
        Console.WriteLine("sbyte: " + sb);
        Console.WriteLine("short: " + s);
        Console.WriteLine("ushort: " + us);
        Console.WriteLine("int: " + i);
        Console.WriteLine("uint: " + ui);
        Console.WriteLine("long: " + l);
        Console.WriteLine("ulong: " + ul);

        Console.WriteLine("\n---- FLOATING TYPES ----");
        Console.WriteLine("float: " + f);
        Console.WriteLine("double: " + d);
        Console.WriteLine("decimal: " + dm);

        Console.WriteLine("\n---- OTHER TYPES ----");
        Console.WriteLine("char: " + ch);
        Console.WriteLine("bool: " + isActive);
        Console.WriteLine("string: " + name);
    }
}
