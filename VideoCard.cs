using System;

public class VideoCard
{
    public void Start() => Console.WriteLine("Відеокарта: запуск.");
    public void CheckMonitorConnection() => Console.WriteLine("Відеокарта: перевірка зв'язку з монітором.");
    public void DisplayRamInfo() => Console.WriteLine("Відеокарта: виведення даних про оперативну пам'ять.");
    public void DisplayOpticalDriveInfo() => Console.WriteLine("Відеокарта: виведення інформації про пристрій для читання дисків.");
    public void DisplayHddInfo() => Console.WriteLine("Відеокарта: виведення даних про вінчестер.");
    public void DisplayFarewellMessage() => Console.WriteLine("Відеокарта: вивести на монітор дані прощальне повідомлення.");
}