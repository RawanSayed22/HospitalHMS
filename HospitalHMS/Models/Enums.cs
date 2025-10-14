using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Models
{
    public enum Gender
    {
        Male,
        Female
    }
    /// <summary>
    /// Represents the type of hospital room.
    /// </summary>
    public enum RoomType
    {
        General,
        ICU,
        Private,
        Emergency
    }
    /// <summary>
    /// Represents staff roles for hospital employees.
    public enum StaffRole
    {
        Doctor,
        Nurse,
        Technician,
        Administrator
    }
    /// <summary>
    /// Represents the type of bill item in a patient’s invoice.
    /// </summary>
    public enum BillItemType
    {
        Consultation,
        Medicine,
        Surgery,
        RoomCharge,
        Laboratory,
        Miscellaneous
    }

}
