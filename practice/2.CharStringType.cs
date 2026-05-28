class CharStringType {

  static void printSizeAndTypeOfChar(){
      Console.WriteLine(sizeof(char));
      Console.WriteLine(typeof(char));
  }

  static void escapeSequence(){
    Console.WriteLine("this \u000A is a \t very \v good morning \\");
  } 

  static void stringInterpolation(){
    string name = "samir";
    Console.WriteLine("Hello"+name+" this  is a  very  good morning"); 
  } 

  public static void invoke (){
    stringInterpolation();
  }
}
