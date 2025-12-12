using AutoMapper;
using Entities.Concrete.Material;
using Entities.Concrete.WorkOrder;
using Entities.Dtos.Materials;
using NetOpenX.Rest.Client.Model.NetOpenX;

namespace Business.Helpers
{
    public class AutoMapperHelper : Profile
    {
        public AutoMapperHelper()
        {
            CreateMap<RawMaterial, MaterialsSerialDto>()
                .ForMember(x => x.Amount, y => y.MapFrom(t => t.StharGcmik))
                .ForMember(x => x.LotNo, y => y.MapFrom(t => t.Description))
                .ForMember(x => x.SerialNo, y => y.MapFrom(t => t.SerialNo))
                .ForMember(x => x.Ratio, y => y.MapFrom(t => t.Ratio))
                .ReverseMap();

            CreateMap<Paint, MaterialsSerialDto>()
                .ForMember(x => x.Amount, y => y.MapFrom(t => t.StharGcmik))
                .ForMember(x => x.LotNo, y => y.MapFrom(t => t.Description))
                .ForMember(x => x.SerialNo, y => y.MapFrom(t => t.SerialNo))
                .ForMember(x => x.Ratio, y => y.MapFrom(t => t.Ratio))
                .ReverseMap();

            CreateMap<MaterialsSerialDto, ItemSlipLineSeries>()
                .ForMember(x => x.Seri1, y => y.MapFrom(t => t.SerialNo))
                .ForMember(x => x.Aciklama1, y => y.MapFrom(t => t.LotNo))
                .ForMember(x => x.Miktar, y => y.MapFrom(t => t.Amount))
                .ReverseMap();


            CreateMap<MaterialsDto, ItemSlipLines>()
                .ForMember(x => x.SeriTakibi, y => y.MapFrom(t => "E"))
                .ForMember(x => x.StokKodu, y => y.MapFrom(t => t.StockCode))
                .ForMember(x => x.Gir_Depo_Kodu, y => y.MapFrom(t => t.EntranceCode))
                .ForMember(x => x.DEPO_KODU, y => y.MapFrom(t => t.ExitCode))
                .ForMember(x => x.STra_GCMIK, y => y.MapFrom(t => t.Amount))
                .ForMember(x => x.STra_NF, y => y.MapFrom(t => 0D))
                .ForPath(x => x.KalemSeri, y => y.MapFrom(t => t.Serial))
                .ReverseMap();

            CreateMap<PaintUse, RawMaterialUse>().ReverseMap();
            CreateMap<Paint, RawMaterial>().ReverseMap();


            CreateMap<PaintList, WorkOrderDispatch>().ReverseMap();
        }
    }
}