using Domain.Entities.Base;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Client : Entity
{
    public Username Username { get; private set; }

    private Client()
    {
    }
    public Client(
        Guid id,
        Username username)
        : base(id)
    {
        Username = username;
    }
}