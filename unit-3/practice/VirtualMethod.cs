namespace VirtualMethodNs {
    class VirtualClass1 {
        public virtual void sayHello() {
            Console.WriteLine("Hello from VirtualClass1");
        }
    }

    class VirtualClass2 : VirtualClass1 {
        public override void sayHello() {
            Console.WriteLine("Hello from VirtualClass2");
        }

    }
}
