class Conversion {
  public static int casteType (){
    int x = 123456;
    long y = x;
    short z = (short)x;
    int p = (int)z;

    Console.WriteLine(x);
    Console.WriteLine(y);
    Console.WriteLine(z);
    Console.WriteLine(p);
    
    return x;
  }
}
