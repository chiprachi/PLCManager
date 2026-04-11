using PlcManager.Models;
using PlcManager.Services;

public class MappingEngine
{
    private readonly PlcService _plcService;
    private readonly List<TagMapping> _mappings;
    private CancellationTokenSource _cts;

    public MappingEngine(PlcService plcService, List<TagMapping> mappings)
    {
        _plcService = plcService;
        _mappings = mappings;
    }

    public void Start()
    {
        _cts = new CancellationTokenSource();

        Task.Run(async () =>
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                foreach (var map in _mappings)
                {
                    try
                    {
                        var val = _plcService.Read(map.FromPlcId, map.FromTag.Address);

                        map.CurrentValue = val;
                        map.IsActive = true;

                        _plcService.Write(map.ToPlcId, map.ToTag.Address, val);
                    }
                    catch
                    {
                        map.IsActive = false;
                    }
                }

                await Task.Delay(200);
            }
        });
    }

    public void Stop()
    {
        _cts?.Cancel();
    }
}