public delegate int MyDelegate(int x, int y);

class DelegateDemo {
    public int MyMethod(int x, int y) {
        return x + y;
    }

    public void execute() {
        MyDelegate del = new MyDelegate(MyMethod);
        int result = del(5, 10);
        Console.WriteLine("Result: " + result);
    }   
}