/*
1. make a method that takes a value type and a reference type as parameters, and modifies them inside the method. Then, call this method from the main method and print the values before and after the method call to see the difference between value types and reference types.

  pass args
  print arg
  assign value to new variable
  print that new value
  change in origin arg and new value
  print old value and new value
*/

class ValueVsReferenceType {
  void demonstrateValueType(
    // vlaue type arg
    ) {
    Console.WriteLine("Hello World");
  }

  // void demonstrateReferenceType(
  //   ) {
  // }

  public static void invoke(){
    ValueVsReferenceType t = new ValueVsReferenceType();
    t.demonstrateValueType();
  }
}
