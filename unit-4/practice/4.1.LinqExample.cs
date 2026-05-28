class LinqExample {
  
  public static void invoke(){
    string[] names = {"Bill", "Steve", "James", "Mohan" };
    
    // LINQ Query
    var myLinqQuery = from name in names
        where name.Contains('a')
        select name;
    
    // Query execution
    foreach(string name in myLinqQuery)
        Console.Write(name + " ");
  }
}
