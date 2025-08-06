using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_polymorphisom
{
    class A
    {
        private int x;
        protected int y;
        public int z;
        public A()
        {
            x = 0; y = 0; z = 0;
            Console.WriteLine("CLASS A empty CONSTRUCTOR CALLED");
        }
        public A(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            Console.WriteLine("CLASS A parameterized CONSTRUCTOR CALLED");
        }
        ~A()
        {
            Console.WriteLine("CLASS A DESTRUCTOR CALLED");
        }
    }
    class B : A
    {
        private int w;
        protected int h;
        public int j;
        public B()
        {
            //x = 0;
            y = 0;
            z = 0;
            Console.WriteLine("CLASS B empty CONSTRUCTOR CALLED");
        }
        public B(int x, int y, int z) : base(x, y, z)
        {
            this.w = x;
            this.h = y;
            this.j = z;
            Console.WriteLine("CLASS B parameterized CONSTRUCTOR CALLED");
        }
        ~B()
        {
            Console.WriteLine("CLASS B DESTRUCTOR CALLED");
        }

    }
    class C : B
    {
        public C()
        {
            y = 0;
            z = 0;
            //w= 0;
            h = 0;
            j = 0;
            Console.WriteLine("CLASS C empty CONSTRUCTOR CALLED");
        }
        public C(int x, int y, int z) : base(x, y, z)
        {
            Console.WriteLine("CLASS C parameterized CONSTRUCTOR CALLED");
        }
        ~C()
        {
            Console.WriteLine("CLASS C DESTRUCTOR CALLED why");
        }
    }
    public class Teacher
    {
        private int id;
        public int Id
        {
            get { return id; }//read
            set { id = value; }//write
        }
        private string name;
        public string Name
        {
            get { return name; }//read
            set { name = value; }//write
        }
        public string dob;
        public Teacher()//empty constructor
        {
            id = 10;
            name = "John";
            dob = "7/22/90";
        }
        public Teacher(int id, string name, string dob)
        {
            //parameterized constructor
            this.id = id;
            this.name = name;
            this.dob = dob;
        }
        public Teacher(Teacher t4)
        {
            this.id = t4.id;
            this.name = t4.name;
            this.dob = t4.dob;
        }
        public void print()
        {
            Console.WriteLine(id);
            Console.WriteLine(name);
            Console.WriteLine(dob);
        }
    }


    // Polymorphism example with method overriding
    class Animal
    {
        public virtual void Sound()
        {
            Console.WriteLine("Animal makes sound");
        }
    }

    class Dog : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Dog barks");
        }
    }

    class Cat : Animal
    {
        public override void Sound()
        {
            Console.WriteLine("Cat meows");
        }
    }

    internal class Program
    {    
        static void Main(string[] args)
        {


            Animal a1 = new Dog();
            Animal a2 = new Cat();

            a1.Sound();  // Output: Dog barks
            a2.Sound();  // Output: Cat meows

            //C obj = new C(1, 2, 3);
            // C obj = new C();
        }
        }
}
