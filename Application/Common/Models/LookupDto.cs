using MadrasatyBackend.Application.Common.Mappings;
using MadrasatyBackend.Domain.Entities;

namespace MadrasatyBackend.Application.Common.Models;

// Note: This is currently just used to demonstrate applying multiple IMapFrom attributes.
public class LookupDto : IMapFrom<School>, IMapFrom<Course>
{
    public int Id { get; set; }

    public string? Title { get; set; }
}