
using lab1.EF;
using lab1.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace lab1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Create a new support ticket
        [HttpPost]
        public async Task<IActionResult> CreateTicket(Ticket ticket)
        {
            string? userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Please login first.");
            }

            if (!Guid.TryParse(userId, out Guid customerId))
            {
                return Unauthorized("Invalid session. Please login again.");
            }

            var customer = await _context.Users.FindAsync(customerId);

            if (customer == null || customer.Role != UserRole.Customer)
            {
                return Unauthorized("Only customers can create tickets.");
            }

            var newTicket = new Ticket
            {
                CustomerId = customerId,
                Title = ticket.Title,
                Description = ticket.Description,
                Category = ticket.Category,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(newTicket);

            await _context.SaveChangesAsync();

            return Ok(newTicket);
        }

        // 2. Get all tickets belonging to the logged-in customer
        [HttpGet("my-tickets")]
        public async Task<IActionResult> GetMyTickets()
        {
            string? userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Please login first.");
            }

            if (!Guid.TryParse(userId, out Guid customerId))
            {
                return Unauthorized("Invalid session. Please login again.");
            }

            var tickets = await _context.Tickets
                .Where(t => t.CustomerId == customerId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(tickets);
        }

        // 3. Get a specific ticket by ID
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetTicketById(Guid id)
        {
            string? userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Please login first.");
            }

            if (!Guid.TryParse(userId, out Guid customerId))
            {
                return Unauthorized("Invalid session. Please login again.");
            }

            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t =>
                    t.Id == id && t.CustomerId == customerId);

            if (ticket == null)
            {
                return NotFound("Ticket not found.");
            }

            return Ok(ticket);
        }

        // Get all tickets (Support Agent only)
        [HttpGet("all")]
        public async Task<IActionResult> GetAllTickets()
        {
            string? role = HttpContext.Session.GetString("Role");

            if (role != UserRole.SupportAgent.ToString())
            {
                return Unauthorized("Only Support Agents can view all tickets.");
            }

            var tickets = await _context.Tickets
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(tickets);
        }

        // Update ticket status (Support Agent only)
        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateTicketStatus(
            Guid id, UpdateTicketStatusRequest request)
        {
            string? role = HttpContext.Session.GetString("Role");

            if (role != UserRole.SupportAgent.ToString())
            {
                return Unauthorized("Only Support Agents can update tickets.");
            }

            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
            {
                return NotFound("Ticket not found.");
            }

            if (!Enum.IsDefined(typeof(TicketStatus), request.Status))
            {
                return BadRequest("Invalid ticket status.");
            }

            ticket.Status = request.Status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Ticket status updated successfully.",
                ticket.Id,
                ticket.Status
            });
        }

    }
    public class UpdateTicketStatusRequest
    {
        public TicketStatus Status { get; set; }
    }
}

