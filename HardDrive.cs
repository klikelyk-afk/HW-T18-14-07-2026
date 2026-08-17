using System;

public class HardDrive
{
    public void Start() => Console.WriteLine("Вінчестер: запуск.");
    public void CheckBootSector() => Console.WriteLine("Вінчестер: перевірка завантажувального сектора.");
    public void Stop() => Console.WriteLine("Вінчестер: зупинка пристрою.");
}