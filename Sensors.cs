using System;

public class Sensors
{
    public void CheckVoltage() => Console.WriteLine("Датчики: перевірити напругу.");
    public void CheckPowerSupplyTemp() => Console.WriteLine("Датчики: перевірити температуру у блоці живлення.");
    public void CheckGpuTemp() => Console.WriteLine("Датчики: перевірити температуру відеокарти.");
    public void CheckRamTemp() => Console.WriteLine("Датчики: перевірити температуру оперативної пам'яті.");
    public void CheckAllTemp() => Console.WriteLine("Датчики: перевірити температуру всіх систем.");
}