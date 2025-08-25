using Hospital.ViewModels;
using hospitals.Utilities;
using System.Collections;

namespace Hospital.Services
{
    public interface IHospitalInfo
    {
        PagedResult<HospitalInfoViewModel> GetAll(int pageNumber, int pageSize);
        HospitalInfoViewModel GetHospitalById(int hospitalId);
        void InsertHospitalInfo(HospitalInfoViewModel hospitalInfo);
        void UpdateHospitalInfo(HospitalInfoViewModel hospitalInfo);
        void DeleteHospitalInfo(int id);

    }
}
