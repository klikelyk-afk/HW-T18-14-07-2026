using System;

class Program
{
    static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        ComputerFacade computer = new ComputerFacade();

        computer.BeginWork();

        computer.StopWork();
    }
}