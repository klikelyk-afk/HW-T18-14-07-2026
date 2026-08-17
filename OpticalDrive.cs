using System;

public class OpticalDrive
{
    public void Start() => Console.WriteLine("Пристрій для читання оптичних дисків: запуск.");
    public void CheckDiskPresence() => Console.WriteLine("Пристрій для читання оптичних дисків: перевірка наявності диска.");
    public void ReturnToDefaultPosition() => Console.WriteLine("Пристрій для читання дисків: повернути у вихідну позицію.");
}