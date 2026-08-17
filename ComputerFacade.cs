using System;

public class ComputerFacade
{
    private readonly PowerSupply _powerSupply = new();
    private readonly Sensors _sensors = new();
    private readonly VideoCard _videoCard = new();
    private readonly Ram _ram = new();
    private readonly OpticalDrive _opticalDrive = new();
    private readonly HardDrive _hardDrive = new();

    public void BeginWork()
    {
        Console.WriteLine("=== ЗАВАНТАЖЕННЯ СИСТЕМИ ===");
        _powerSupply.SupplyPower();
        _sensors.CheckVoltage();
        _sensors.CheckPowerSupplyTemp();
        _sensors.CheckGpuTemp();
        _powerSupply.PowerGpu();
        _videoCard.Start();
        _videoCard.CheckMonitorConnection();
        _sensors.CheckRamTemp();
        _powerSupply.PowerRam();
        _ram.StartDevices();
        _ram.AnalyzeMemory();
        _videoCard.DisplayRamInfo();
        _powerSupply.PowerOpticalDrive();
        _opticalDrive.Start();
        _opticalDrive.CheckDiskPresence();
        _videoCard.DisplayOpticalDriveInfo();
        _powerSupply.PowerHdd();
        _hardDrive.Start();
        _hardDrive.CheckBootSector();
        _videoCard.DisplayHddInfo();
        _sensors.CheckAllTemp();
        Console.WriteLine();
    }

    public void StopWork()
    {
        Console.WriteLine("=== ВИМКНЕННЯ СИСТЕМИ ===");
        _hardDrive.Stop();
        _ram.ClearMemory();
        _ram.AnalyzeMemory();
        _videoCard.DisplayFarewellMessage();
        _opticalDrive.ReturnToDefaultPosition();
        _powerSupply.StopPowerGpu();
        _powerSupply.StopPowerRam();
        _powerSupply.StopPowerOpticalDrive();
        _powerSupply.StopPowerHdd();
        _sensors.CheckVoltage();
        _powerSupply.PowerOff();
        Console.WriteLine();
    }
}