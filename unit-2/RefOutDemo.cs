class RefOutDemo {    
    static void Caller()
    {
        string msg = "Samir";
        char char1, char2;
        Print(msg, out char1, out char2);
    }

    static void Print(string message, out char c1, out char c2)
    {
        message = $"Hello {message}";
        c1 = message[0];
        c2 = message[1];
        Console.WriteLine(message); 
    }
}
