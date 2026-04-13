using OnleaveApi.Data;
using OnleaveApi.Model;

namespace OnleaveApi.Services
{
    public class RecordService : IRecordServces
    {
        private readonly AppDbContext context;
        public RecordService(AppDbContext appDbContext)
        {
            context = appDbContext;
        }
        public IEnumerable<T_ONLEAVE_FORM> GetLeaves()
        {
            var leavelist = context.T_ONLEAVE_FORM.ToList();

            return leavelist;
        }

        public void AddLeave(T_ONLEAVE_FORM leave)
        {
            throw new NotImplementedException();
        }

        public void DeleteLeave(T_ONLEAVE_FORM leave)
        {
            throw new NotImplementedException();
        }

        public T_ONLEAVE_FORM? GetLeaveByID(int id)
        {
            var leaveList = context.T_ONLEAVE_FORM.Where(p => p.ctrno == id).FirstOrDefault();
            return leaveList;
        }

        public void UpdateLeave(int id, T_ONLEAVE_FORM leave)
        {
            var leaveList = context.T_ONLEAVE_FORM.Find(id);
            if (leaveList != null)
            {
                leaveList.empno = leave.empname;
                context.SaveChanges();
            }
        }
    }
}
