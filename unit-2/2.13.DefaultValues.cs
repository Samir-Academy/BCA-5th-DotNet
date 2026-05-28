/*
WAP in C# to print the default values of basic data types (int, double, bool, char, string).
*/

class DefaultValues {
  static void getBasicTypeDefaultValues(){
    int defaultInt = default(int);
    double defaultDouble = default(double);
    bool defaultBool = default(bool);
    char defaultChar = default(char);
    string defaultString = default(string);

    Console.WriteLine(defaultInt);
    Console.WriteLine(defaultDouble);
    Console.WriteLine(defaultBool);
    Console.WriteLine(defaultChar);
    Console.WriteLine(defaultString);
  }

  public static void invoke (){
    getBasicTypeDefaultValues();
  }
}
