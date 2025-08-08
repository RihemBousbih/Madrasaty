using MadrasatyBackend.Application.Common.Interfaces;

namespace MadrasatyBackend.Infrastructure.Services;

public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.Now;
}
