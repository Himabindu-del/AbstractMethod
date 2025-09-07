namespace AbstractMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Aclass anObjofAclass = new Aclass();
            anObjofAclass.Method1();
        }
    }

    public abstract class Baseclass
    {
       public abstract void Method1();

    }
    public class Aclass : Baseclass
    {
        public override void Method1()
        {
            Console.WriteLine(ToString());
        }
       
    }
}
