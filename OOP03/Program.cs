namespace OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01

            // a)  What is the difference between Method Overloading and Method Overriding?
            /*
                Method Overloading: Having multiple methods in the same class with the same name but different parameters
                  Resolved at compile-time.

                 Method Overriding: Redefining a parent class's method in a child class with the exact same signature 
                    (name and parameters) to provide a specific implementation. Resolved at runtime.
             */

            //==========================================================================================================
            // b)  What is the difference between Static Binding and Dynamic Binding?
            /*
             Static Binding : The connection between a method call and its definition is resolved at compiletime 
          
                Dynamic Binding : The connection is resolved at runtime based on the actual type of the object 
                
             */
            #endregion

            #region Q02

            // a)  What is the purpose of the sealed keyword when applied to a class? 
            /*
                It prevents inheritance, meaning no other class can inherit from it.
             */

            //====================================================================================================================
            // b)  What is the difference between a sealed class and a sealed method?
            /*
                Sealed Class: Cannot be inherited , no subclasses can be created from it.
                Sealed Method:  It allows the class itself to be inherited,
                 but prevents that specific method from being overridden further by subclasses.
             */

            //===================================================================================================================
            //c) Can a sealed method be overridden? Why?
            /*
                No. Applying sealed to an overridden method explicitly stops the inheritance chain for that method,
                locking its implementation so derived classes cannot modify it
             */

            #endregion
        }
    }
}
