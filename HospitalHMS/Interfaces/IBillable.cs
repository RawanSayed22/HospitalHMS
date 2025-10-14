using HospitalHMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Interfaces
{
    /// <summary>
    /// Represents any object that can generate or calculate a bill.
    /// </summary>
    public interface IBillable
    {
        /// <summary>
        /// Adds a billing item (like medicine, surgery, or consultation).
        /// </summary>
        void AddItem(BillItemType type, string description, decimal amount);

        /// <summary>
        /// Calculates total bill amount.
        /// </summary>
        decimal CalculateBill();

        /// <summary>
        /// Prints the invoice for this bill.
        /// </summary>
        void PrintInvoice();
    }
}
