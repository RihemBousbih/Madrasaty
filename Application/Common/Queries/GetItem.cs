using MediatR;

namespace MadrasatyBackend.Application.Common.Queries;

public class GetItem<T> : IRequest<T>
{
    public int Id { get; set; }
}