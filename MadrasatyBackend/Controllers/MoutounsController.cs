using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using MadrasatyBackend.Application.Common.Exceptions;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Application.Common.Queries;
using MadrasatyBackend.Domain.Entities;
using MediatR;
using NSwag.Annotations;
using WebAPI.Controllers;

namespace MadrasatyBackend.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class MoutounsController : ApiControllerBase { }
    //{
    //    private readonly IApplicationDbContext _context;
    //    private readonly IMapper _mapper;
    //    private readonly IUnitOfWork _unitOfWork;

    //    public MoutounsController(IApplicationDbContext context, IMapper mapper, IUnitOfWork unitOfWork)
    //    {
    //        _context = context;
    //        _mapper = mapper;
    //        _unitOfWork = unitOfWork;
    //    }

    //    [HttpPost]
    //    public async Task<ActionResult<int>> PostMoutoun([FromBody] Moutoun model, CancellationToken cancellationToken)
    //    {
    //        var moutoun = _mapper.Map<Moutoun>(model);
    //        await _unitOfWork.Moutouns.CreateAsync(moutoun);
    //        return moutoun.Id;
    //    }

    //    [HttpGet("{id:int}")]
    //    public async Task<ActionResult<Moutoun>> GetMoutoun(int id, CancellationToken cancellationToken)
    //    {
    //        var moutoun = await _unitOfWork.Moutouns.GetByIdAsync(id);
    //        if (moutoun == null)
    //            throw new NotFoundException(nameof(Moutoun), id);

    //        return Ok(_mapper.Map<Moutoun>(moutoun));
    //    }

    //    [HttpGet]
    //    public async Task<ActionResult<PaginatedList<Moutoun>>> GetMoutouns([FromQuery] FetchDetails request, CancellationToken cancellationToken)
    //    {
    //        if (request.PageNumber < 1)
    //            request.PageNumber = 1;

    //        int skip = (request.PageNumber - 1) * request.PageSize;
    //        int take = request.PageSize;

    //        IEnumerable<Moutoun> moutouns;
    //        int totalCount;

    //        if (string.IsNullOrWhiteSpace(request.Filter))
    //        {
    //            totalCount = await _unitOfWork.Moutouns.GetCountAsync(m => m.Seance.Course.Discipline.SchoolId == request.itemID);
    //            moutouns = await _unitOfWork.Moutouns.GetAllByKeyIncludingAsync(
    //                m => m.Seance.Course.Discipline.SchoolId == request.itemID,
    //                skip,
    //                take,
    //                m => m.Poem,
    //                m => m.Seance,
    //                m => m.Student
    //            );
    //        }
    //        else
    //        {
    //            totalCount = await _unitOfWork.Moutouns.GetCountAsync(m => m.Seance.Course.Discipline.SchoolId == request.itemID && m.Poem.Title.Contains(request.Filter));
    //            moutouns = await _unitOfWork.Moutouns.GetAllByKeyIncludingAsync(
    //                m => m.Seance.Course.Discipline.SchoolId == request.itemID && m.Poem.Title.Contains(request.Filter),
    //                skip,
    //                take,
    //                m => m.Poem,
    //                m => m.Seance,
    //                m => m.Student
    //            );
    //        }

    //        var result = _mapper.Map<List<Moutoun>>(moutouns);
    //        var pagedResult = new PaginatedList<Moutoun>(result, totalCount, request.PageNumber, request.PageSize);

    //        return Ok(pagedResult);
    //    }

    //    [HttpPut("{id:int}")]
    //    public async Task<IActionResult> PutMoutoun(int id, [FromBody] Moutoun model, CancellationToken cancellationToken)
    //    {
    //        var existingMoutoun = await _unitOfWork.Moutouns.GetByIdAsync(id);
    //        if (existingMoutoun == null)
    //            throw new NotFoundException(nameof(Moutoun), id);

    //        _mapper.Map(model, existingMoutoun);
    //        _context.Moutouns.Update(existingMoutoun);
    //        await _context.SaveChangesAsync(cancellationToken);

    //        return NoContent();
    //    }

    //    [HttpDelete("{id:int}")]
    //    public async Task<IActionResult> DeleteMoutoun(int id, CancellationToken cancellationToken)
    //    {
    //        var moutoun = await _unitOfWork.Moutouns.GetByIdAsync(id);
    //        if (moutoun == null)
    //            throw new NotFoundException(nameof(Moutoun), id);

    //        await _unitOfWork.Moutouns.DeleteAsync(moutoun);
    //        return NoContent();
    //    }
    //}
}