using Microsoft.EntityFrameworkCore;
using Stackd.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Stackd.Services
{
    /// <summary>
    /// Anica Janjic 991799177
    /// This is used to implement our methods that are being called in the Controller class.
    /// Creating the methods here, so it doesn't directly interact with our database directly.
    /// </summary>
    public class TicketRepository : ITicketServices
    {
        /// <summary>
        /// holds the database context used for saving data
        /// </summary>
        private readonly StackdDb _context;

        /// <summary>
        /// constructor to pass all the StackdDb implementations (dependency injection)
        /// </summary>
        public TicketRepository(StackdDb context)
        {
            _context = context;
        }

        /// <summary>
        /// grabs all the submitted ticket data from the database into a list
        /// </summary>
        public IEnumerable<Ticket> GetTickets()
        {
            return _context.Tickets.Include(t => t.User).ToList();
        }

        /// <summary>
        /// adds the new ticket to the database
        /// </summary>
        public Ticket AddTicket(Ticket ticket)
        {
            ticket.Status = "Open";
            _context.Tickets.Add(ticket);
            _context.SaveChanges();
            return ticket;
        }
    }
}
