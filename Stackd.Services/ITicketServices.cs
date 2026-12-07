using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stackd.Services
{
    /// <summary>
    /// Anica Janjic 991799177
    /// this is used to specify what methods exist for ticket feature
    /// </summary>
    public interface ITicketServices
    {
        /// <summary>
        /// this is used to return a list of all submitted tickets
        /// </summary>
        IEnumerable<Ticket> GetTickets();

        /// <summary>
        /// this is used to add ticket and then save into the database
        /// </summary>
        Ticket AddTicket(Ticket ticket);
    }
}
