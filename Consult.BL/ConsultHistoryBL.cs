using System;
using AutoMapper;
using Consult.BL.DTO;
using Consult.DAL;
using Consult.BO.Models;

namespace Consult.BL;

public class ConsultHistoryBL : IConsultHistoryBL
{
    private readonly IMapper _mapper;
    private readonly IConsultHistory _consultHistoryDAL;
    public ConsultHistoryBL(IMapper mapper, IConsultHistory consultHistoryDAL)
    {
        _mapper = mapper;
        _consultHistoryDAL = consultHistoryDAL ?? throw new ArgumentNullException(nameof(consultHistoryDAL));
    }

    public ConsultHistoryDTO AddConsultHistory(ConsultHistoryInsertDTO consultHistoryInsertDto)
    {
        try
        {
            var newConsultHistory = _mapper.Map<ConsultHistory>(consultHistoryInsertDto);
            _consultHistoryDAL.Create(newConsultHistory);
            var result = _mapper.Map<ConsultHistoryDTO>(newConsultHistory);
            return result;
        }
        catch (System.Exception ex)
        {
            // Log the exception (logging mechanism not shown here)
            throw new ArgumentException($"An error occurred while adding the consultation. {ex.Message}", ex);
        }
    }

    public void DeleteConsultHistory(int id)
    {
        try
        { 
            _consultHistoryDAL.Delete(id);
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException($"An error occurred while deleting the consultation with ID {id}. {ex.Message}", ex);
        }
    }

    public IEnumerable<ConsultHistoryDTO> GetConsultHistories()
    {
        var consultHistories = _consultHistoryDAL.GetAll();
        var consultHistoryDtos = _mapper.Map<IEnumerable<ConsultHistoryDTO>>(consultHistories);
        if (consultHistoryDtos == null)
        {
            throw new Exception("No consult histories found.");
        }
        return consultHistoryDtos;
    }

    public ConsultHistoryDTO GetConsultHistoryById(int id)
    {
        var consultHistory = _consultHistoryDAL.GetById(id);
        if (consultHistory == null)
        {
            throw new KeyNotFoundException($"Consult history with ID {id} not found.");
        }
        var consultHistoryDto = _mapper.Map<ConsultHistoryDTO>(consultHistory);
        return consultHistoryDto;
    }

    public ConsultHistoryDTO UpdateConsultHistory(ConsultHistoryDTO consultHistoryUpdateDto)
    {
        try
        {
            var editConsultHistory = _mapper.Map<ConsultHistory>(consultHistoryUpdateDto);
            _consultHistoryDAL.Update(editConsultHistory);
            var result = _mapper.Map<ConsultHistoryDTO>(editConsultHistory);
            return result;
        }
        catch (System.Exception ex)
        {
            throw new ArgumentException($"An error occurred while updating the consultation. {ex.Message}", ex);
        }
    }
    // Implement methods for Consult History business logic here
}
