using OnleaveApi.Model;

namespace OnleaveApi.Services
{
    public interface IRecordServces
    {
        IEnumerable<T_ONLEAVE_FORM> GetLeaves();
        T_ONLEAVE_FORM? GetLeaveByID(int id);
        void AddLeave(T_ONLEAVE_FORM leave);
        void UpdateLeave(int id,T_ONLEAVE_FORM leave);
        void DeleteLeave(T_ONLEAVE_FORM leave);
    }
}
