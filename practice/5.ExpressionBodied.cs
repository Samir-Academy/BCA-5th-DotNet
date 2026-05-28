class ExpressionBodied {
  static int area (int x) =>  4 * x;
  static int area (int x, int y) =>  x * y ;
  static int area (int x, int y, int z) =>  x * y * z;

  public static void invoke() {
    Console.WriteLine(area(5));
    Console.WriteLine(area(5,6));
    Console.WriteLine(area(5,6,7));
  }
}
