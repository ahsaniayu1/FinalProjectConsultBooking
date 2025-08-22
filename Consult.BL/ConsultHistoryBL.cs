using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Consult.BL.DTO;
using Consult.DAL;
using Consult.BO.Models;

namespace Consult.BL;

public class ConsultHistoryBL : IConsultHistoryBL
{
    private readonly IMapper _mapper;
    private readonly IConsultHistory _consultHistoryDAL;
    private readonly IDealerCar _dealerCarDAL;
    private readonly ISalesPerson _salesPersonDAL;

    public ConsultHistoryBL(
        IMapper mapper,
        IConsultHistory consultHistoryDAL,
        IDealerCar dealerCarDAL,
        ISalesPerson salesPersonDAL)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _consultHistoryDAL = consultHistoryDAL ?? throw new ArgumentNullException(nameof(consultHistoryDAL));
        _dealerCarDAL = dealerCarDAL ?? throw new ArgumentNullException(nameof(dealerCarDAL));
        _salesPersonDAL = salesPersonDAL ?? throw new ArgumentNullException(nameof(salesPersonDAL));
    }

    public ConsultHistoryDTO AddConsultHistory(ConsultHistoryInsertDTO consultHistoryInsertDto)
    {
        try
        {
            // 1. Map DTO to entity
            var newConsultHistory = _mapper.Map<ConsultHistory>(consultHistoryInsertDto);

            // 2. Set default fields
            newConsultHistory.Status = "Booked";
            newConsultHistory.Notes = null;

            newConsultHistory.BookingCode = GenerateUniqueBookingCode();

            // 3. Set CarId and SalesPersonId from DealerCar
            if (consultHistoryInsertDto.DealerCarId.HasValue)
            {
                var dealerCar = _dealerCarDAL.GetById(consultHistoryInsertDto.DealerCarId.Value);

                if (dealerCar != null)
                {
                    newConsultHistory.CarId = dealerCar.CarId;

                    if (dealerCar.DealerId.HasValue)
                    {
                        var salesPerson = _salesPersonDAL.GetByDealerId(dealerCar.DealerId.Value);
                        if (salesPerson != null)
                        {
                            newConsultHistory.SalesPersonId = salesPerson.SalesPersonId;
                        }
                    }
                }
            }

            // 4. Save to database
            _consultHistoryDAL.Create(newConsultHistory);

            // 5. Optionally fetch it with includes
            var inserted = _consultHistoryDAL.GetByIdWithIncludes(newConsultHistory.ConsultId);

            // 6. Map to DTO and return
            var result = _mapper.Map<ConsultHistoryDTO>(inserted ?? newConsultHistory);
            return result;
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"An error occurred while adding the consultation. {ex.Message}", ex);
        }
    }

    private string GenerateUniqueBookingCode()
    {
        var random = new Random();
        string bookingCode;

        do
        {
            var digits = new char[8];
            for (int i = 0; i < 8; i++)
            {
                digits[i] = (char)('0' + random.Next(10));
            }

            bookingCode = "BX" + new string(digits);

            // Check if the generated code already exists in DB
            bool exists = _consultHistoryDAL.ExistsByBookingCode(bookingCode);
            if (!exists)
                break;

        } while (true);

        return bookingCode;
    }

    public void DeleteConsultHistory(int id)
    {
        try
        {
            _consultHistoryDAL.Delete(id);
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"An error occurred while deleting the consultation with ID {id}. {ex.Message}", ex);
        }
    }

    public IEnumerable<ConsultHistoryDTO> GetConsultHistories()
    {
        var consultHistories = _consultHistoryDAL.GetAll();
        var consultHistoryDtos = _mapper.Map<IEnumerable<ConsultHistoryDTO>>(consultHistories);

        if (consultHistoryDtos == null || !consultHistoryDtos.Any())
        {
            throw new Exception("No consult histories found.");
        }

        return consultHistoryDtos;
    }

    public ConsultHistoryDTO GetById(int id)
    {
        var consultHistory = _consultHistoryDAL.GetById(id);
        if (consultHistory == null)
        {
            throw new KeyNotFoundException($"Consult history with ID {id} not found.");
        }

        return _mapper.Map<ConsultHistoryDTO>(consultHistory);
    }

    public IEnumerable<ConsultHistoryDTO> GetConsultHistoryByGuestId(int guestId)
    {
        var consultHistories = _consultHistoryDAL.GetAll()
                                                  .Where(ch => ch.GuestId == guestId);
        return _mapper.Map<IEnumerable<ConsultHistoryDTO>>(consultHistories);
    }

    public ConsultHistoryDTO UpdateConsultHistory(int id, string notes, string status)
    {
        try
        {
            var existing = _consultHistoryDAL.GetById(id);

            if (existing == null)
            {
                throw new ArgumentException($"Consultation with ID {id} not found.");
            }

            existing.Status = status;
            existing.Notes = notes;

            _consultHistoryDAL.Update(existing);

            return _mapper.Map<ConsultHistoryDTO>(existing);
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"An error occurred while updating the consultation. {ex.Message}", ex);
        }
    }

    public ConsultHistoryDTO GetByBookingCode(string bookingCode)
    {
        var consult = _consultHistoryDAL.GetByBookingCode(bookingCode);
        return _mapper.Map<ConsultHistoryDTO>(consult);
    }

    object IConsultHistoryBL.GetByBookingCode(string code)
    {
        return GetByBookingCode(code);
    }
}
