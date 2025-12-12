using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Business.Handlers.RawMaterials.Commands;
using Business.Services;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class denemeController: ControllerBase
    {
        private Peksan23Context _context;
        private IMediator _mediator;
        private IConfiguration _configuration;

        private OnesignalManager _onesignalManager;

        public denemeController(Peksan23Context context, IMediator mediator, IConfiguration configuration,
            OnesignalManager onesignalManager)
        {
            _context = context;
            _mediator = mediator;
            _configuration = configuration;
            _onesignalManager = onesignalManager;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> varilonaydeneme(string datno)
        {
             _context.VarilOnays.Add(new VarilOnay
            {
                DatNo = datno,
                Onaylandi = false
            });

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("machine")]
        public async Task<IActionResult> getmachine()
        {
            var getmachine = await _context.Machines.ToListAsync();
            return Ok(getmachine);
        }

        [HttpPost]
        public async Task<IActionResult> post(CreateMaterialsCommand req)
        {
            var deneme = await _mediator.Send(req);

            return Ok(deneme.Data);
        }

        [HttpGet("staff")]
        public async Task<IActionResult> getstaff()
        {
            var getmachine = await _context.Staffs.ToListAsync();
            return Ok(getmachine);
        }


        [HttpGet("dispatch")]
        public async Task<IActionResult> GetDispatch(string workOrder, int barrelKg)
        {
            var getmachine = await _context.WorkOrderDispatches
                .FromSqlInterpolated($"exec _rp_isemri_sevk_proc {workOrder},{barrelKg}")
                .ToListAsync();
            return Ok(getmachine);
        }


        [HttpGet("barrel")]
        public async Task<IActionResult> getBarrels()
        {
            var getBarrels = _configuration.GetSection("Barrels").Get<List<int>>();
            return Ok(getBarrels);
        }

        [HttpPost("onesignal")]
        public async Task<IActionResult> Onesignal()
        {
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
                .ToListAsync();


            object data = new
            {
                raw_materials = requestedStocks
            };

            var deneme = await _onesignalManager.SendNoti("Hammadde Talep İsteği",
                "Hammadde talep isteğinde bulunduldu, görüntülemek için tıklayınız.",
                data);

            return Ok(deneme);
        }
    }
}