void F1()
{
    //try
    //{
        Console.WriteLine("Executing F1");
        F2();
    //}
    //catch (Exception ex)
    //{
    //    Console.WriteLine("Caught exception in F1");
    //    //throw;
    //}
}

void F2()
{
    try
    {
        Console.WriteLine("Executing F2 - try block");
        F3();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Caught exception in F2");
        throw ex;
    }
}

void F3()
{
    Console.WriteLine("Executing F3");
    F4();
}

void F4()
{
    Console.WriteLine("Executing F4");
    //Console.WriteLine(Environment.StackTrace);
    throw new Exception("Exception from F4");
}

F1();