using AutoMapper;
using ParcelManager.Model.DataModels;
using ParcelManager.ViewModels.VM;

namespace ParcelManager.Services.Configuration.Profiles;

// =========================
// [ZADANIE 4.1] AutoMapper Profile - mapowania
// =========================
public class MainProfile : Profile
{
    public MainProfile()
    {
        CreateMap<Address, AddressVm>().ReverseMap();
        CreateMap<Address, AddOrUpdateAddressVm>().ReverseMap();

        CreateMap<Parcel, ParcelVm>().ReverseMap();
        CreateMap<Parcel, AddOrUpdateParcelVm>().ReverseMap();
    }
}
