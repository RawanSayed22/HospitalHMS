using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Interfaces
{
    /// <summary>
    /// Defines staff-related behavior for hospital employees.
    /// </summary>
    public interface IStaff
    {
        /// <summary>
        /// Performs the staff member's main duty.
        /// </summary>
        void PerformDuty();

        /// <summary>
        /// Calculates the monthly bonus for the staff member.
        /// </summary>
        decimal CalculateMonthlyBonus();
    }
}

