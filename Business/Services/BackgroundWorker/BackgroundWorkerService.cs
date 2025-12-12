using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DataAccess.Concrete.EntityFramework.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Business.Services.BackgroundWorker;

public class BackgroundWorkerService: BackgroundService
{
    private readonly OnesignalManager _onesignalManager;
    private readonly TimeSpan _period;

    private readonly Peksan23Context _context;

    public BackgroundWorkerService(OnesignalManager onesignalManager, Peksan23Context context,
        IConfiguration configuration)
    {
        _onesignalManager = onesignalManager;

        _period = TimeSpan.FromMinutes((configuration.GetSection("NotificationTimeSpan").Get<double>()));
        _context = context;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_period);


        while ( !stoppingToken.IsCancellationRequested &&
                await timer.WaitForNextTickAsync(stoppingToken) )
        {
            try
            {
                await DoWorkAsync(stoppingToken);
            }
            catch ( Exception ex )
            {
                Console.WriteLine($"Background worker hatası: {ex.Message}");
            }
        }
    }

    private async Task DoWorkAsync(CancellationToken stoppingToken)
    {
        if ( stoppingToken.IsCancellationRequested )
            return;
        var requestedStocks = await _context.RPStokSevks.Where(x => !x.SevkEdildi)
            .Join(_context.Tblstsabits,
                x => x.StokKodu,
                y => y.StokKodu,
                (x, y) => new
                {
                    stockCode = x.StokKodu,
                    stockName = y.StokAdi,
                    amount = x.Miktar
                })
            .ToListAsync(stoppingToken);
        if ( !requestedStocks.Any() )
        {
            await Task.CompletedTask;
            return;
        }

        object data = new
        {
            raw_materials = requestedStocks
        };

        await _onesignalManager.SendNoti("Hammadde Talep İsteği",
            "Hammadde talep isteğinde bulunduldu, görüntülemek için tıklayınız.", data);
        Console.WriteLine("Background worker çalıştı: " + DateTime.Now);

        await Task.CompletedTask;
    }
}