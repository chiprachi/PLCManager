using S7.Net;
using PlcManager.Models;

namespace PlcManager.Services;

public class PlcRuntime
{
    public PlcConnection Config { get; set; }
    public Plc PlcClient { get; set; }
    public List<PlcTag> Tags { get; set; } = new();
    public CancellationTokenSource TokenSource { get; set; }
}

public class PlcService
{
    private readonly Dictionary<int, PlcRuntime> _runtimes = new();

    public void Start(PlcConnection plc)
    {
        var runtime = new PlcRuntime
        {
            Config = plc,
            PlcClient = new Plc(CpuType.S71500, plc.IpAddress, plc.Rack, plc.Slot),
            TokenSource = new CancellationTokenSource()
        };

        runtime.PlcClient.Open();
        _runtimes[plc.Id] = runtime;

        Task.Run(() => ReadLoop(runtime));
    }

    private async Task ReadLoop(PlcRuntime runtime)
    {
        while (!runtime.TokenSource.Token.IsCancellationRequested)
        {
            foreach (var tag in runtime.Tags)
            {
                try
                {
                    var value = runtime.PlcClient.Read(tag.Address);
                }
                catch { }
            }
            await Task.Delay(100);
        }
    }

    public object Read(int plcId, string address)
        => _runtimes[plcId].PlcClient.Read(address);

    public void Write(int plcId, string address, object value)
        => _runtimes[plcId].PlcClient.Write(address, value);
}