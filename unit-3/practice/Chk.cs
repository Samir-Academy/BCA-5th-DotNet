class Chk {
    // int a, b;

    // Chk (int a, int b) {
    //     this.a = a;
    //     this.b = b;
    // }

    // int sum() {
    //     return this.a + this.b;
    // }

    // int product() {
    //     return this.a * this.b;
    // }

    int a { get;set;}
    int b { get; set; }
    
    int sum {
        get { return a + b; }
    }

    public static void invoke () {
        Chk obj = new Chk();
        obj.a = 5;
        obj.b = 10;

        Console.WriteLine(obj.sum);
        // Console.WriteLine(new Chk(5,10).product());
    }
}
