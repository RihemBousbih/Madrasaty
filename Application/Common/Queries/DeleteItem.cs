using MediatR;

namespace MadrasatyBackend.Application.Common.Queries;

public record DeleteItem<T> : IRequest
{
    public DeleteItem(int id)
    {
        Id = id;
    }
    public int Id { get; set; }
}