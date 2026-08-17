using System;

public class PowerSupply
{
    public void SupplyPower() => Console.WriteLine("Блок живлення: подати живлення.");
    public void PowerGpu() => Console.WriteLine("Блок живлення: подати на відеокарту.");
    public void PowerRam() => Console.WriteLine("Блок живлення: подати на оперативну пам'ять.");
    public void PowerOpticalDrive() => Console.WriteLine("Блок живлення: подати живлення на пристрій для читання оптичних дисків.");
    public void PowerHdd() => Console.WriteLine("Блок живлення: подати живлення на вінчестер.");

    public void StopPowerGpu() => Console.WriteLine("Блок живлення: припинити живлення відеокарти.");
    public void StopPowerRam() => Console.WriteLine("Блок живлення: припинити живлення оперативної пам'яті.");
    public void StopPowerOpticalDrive() => Console.WriteLine("Блок живлення: припинити живлення пристрою для читання дисків.");
    public void StopPowerHdd() => Console.WriteLine("Блок живлення: припинити живлення вінчестера.");
    public void PowerOff() => Console.WriteLine("Блок живлення: вимкнення.");
}