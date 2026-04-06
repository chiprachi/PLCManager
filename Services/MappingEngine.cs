using PlcManager.Models;

namespace PlcManager.Services;

public class MappingEngine
{
    private readonly PlcService _plcService;
    private readonly List<TagMapping> _mappings;

    public MappingEngine(PlcService plcService, List<TagMapping> mappings)
    {
        _plcService = plcService;
        _mappings = mappings;
    }

    public void Start()
    {
        Task.Run(async () =>
        {
            while (true)
            {
                foreach (var map in _mappings)
                {
                    try
                    {
                        var val = _plcService.Read(map.FromPlc.Id, map.FromTag.Address);
                        _plcService.Write(map.ToPlc.Id, map.ToTag.Address, val);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                await Task.Delay(100);
            }
        });
    }
}