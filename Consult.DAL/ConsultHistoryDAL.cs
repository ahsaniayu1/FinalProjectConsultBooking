using Consult.BO.Models;
using System;
using Microsoft.EntityFrameworkCore;

namespace Consult.DAL
{
    public class ConsultHistoryDAL : IConsultHistory
    {
        private readonly AutomotiveConsultContext _context;
        public ConsultHistoryDAL(AutomotiveConsultContext context)
        {
            _context = context;
        }

        public ConsultHistory Create(ConsultHistory item)
        {
            try
            {
                item.Status = "Booked";   // Default value for Status

                // Generate unique BookingCode
                item.BookingCode = GenerateUniqueBookingCode();

                _context.ConsultHistories.Add(item);
                _context.SaveChanges();
                return item;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while adding the ConsultHistory record.", ex);
            }
        }

        private string GenerateBookingCode()
        {
            var random = new Random();
            var digits = new char[8];

            for (int i = 0; i < 8; i++)
            {
                digits[i] = (char)('0' + random.Next(0, 10));
            }

            return "BX" + new string(digits);
        }

        private string GenerateUniqueBookingCode()
        {
            string code;
            bool exists;

            do
            {
                code = GenerateBookingCode();
                exists = _context.ConsultHistories.Any(ch => ch.BookingCode == code);
            } while (exists);

            return code;
        }
        public void Delete(int id)
        {
            try
            {
                var consultHistory = GetById(id);  // Assuming you have GetById(int) for ConsultHistory

                if (consultHistory == null)
                {
                    throw new Exception($"ConsultHistory with ID {id} not found.");
                }

                _context.ConsultHistories.Remove(consultHistory);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the ConsultHistory.", ex);
            }
        }

        public IEnumerable<ConsultHistory> GetAll()
        {
            return _context.ConsultHistories
                .Include(c => c.Car)
                .Include(c => c.Guest)
                .Include(c => c.SalesPerson)
                    .ThenInclude(sp => sp.Dealer)
                .Include(ch => ch.DealerCar)
                    .ThenInclude(dc => dc.Dealer)
                .ToList();
        }

        public IEnumerable<ConsultHistory> GetByConsultDate(DateTime consultDate)
        {
            return _context.ConsultHistories
                .Where(c => c.ConsultDate.HasValue && c.ConsultDate.Value.Date == consultDate.Date)
                .ToList();
        }


        public IEnumerable<ConsultHistory> GetByGuestId(int guestId)
        {
            return _context.ConsultHistories
                .Include(c => c.Car)
                .Include(c => c.Guest)
                .Include(c => c.SalesPerson)
                    .ThenInclude(sp => sp.Dealer)
                .Include(ch => ch.DealerCar)
                    .ThenInclude(dc => dc.Dealer)
                .Where(c => c.GuestId == guestId)
                .ToList();
        }

        public ConsultHistory GetById(int id)
        {
            return _context.ConsultHistories
                .Include(c => c.Car)
                .Include(c => c.Guest)
                .Include(c => c.SalesPerson)
                    .ThenInclude(sp => sp.Dealer)
                .FirstOrDefault(c => c.ConsultId == id);
        }

        public IEnumerable<ConsultHistory> GetBySalesPersonId(int salesPersonId)
        {
            return _context.ConsultHistories
                .Where(c => c.SalesPersonId == salesPersonId)
                .ToList();
        }

        public IEnumerable<ConsultHistory> GetByStatus(string status)
        {
            return _context.ConsultHistories
                .Where(c => c.Status == status)
                .ToList();
        }

        public ConsultHistory Update(ConsultHistory item)
        {
            try
            {
                var existing = _context.ConsultHistories.FirstOrDefault(c => c.ConsultId == item.ConsultId);
                if (existing == null)
                {
                    throw new Exception($"ConsultHistory with ID {item.ConsultId} not found.");
                }

                // Only update status and notes
                existing.Status = item.Status;
                existing.Notes = item.Notes;

                _context.SaveChanges();
                return existing;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the ConsultHistory.", ex);
            }
        }

        public ConsultHistory GetByIdWithIncludes(int consultId)
        {
            return _context.ConsultHistories
                .Include(ch => ch.SalesPerson)
                    .ThenInclude(sp => sp.Dealer) // 👈 This is crucial
                .Include(ch => ch.Guest)
                .Include(ch => ch.Car)
                .FirstOrDefault(ch => ch.ConsultId == consultId);
        }

        public bool ExistsByBookingCode(string bookingCode)
        {
            return _context.ConsultHistories.Any(ch => ch.BookingCode == bookingCode);
        }

        public ConsultHistory GetByBookingCode(string bookingCode)
        {
            return _context.ConsultHistories
                .Include(ch => ch.Guest)
                .Include(ch => ch.Car)
                .Include(ch => ch.SalesPerson)
                    .ThenInclude(sp => sp.Dealer)
                .FirstOrDefault(ch => ch.BookingCode == bookingCode);
        }

        object IConsultHistory.GetByBookingCode(string bookingCode)
        {
            return GetByBookingCode(bookingCode);
        }
    }
}
