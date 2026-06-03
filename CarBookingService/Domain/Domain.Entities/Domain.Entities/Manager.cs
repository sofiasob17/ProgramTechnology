using Domain.Entities.Base;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Manager : Entity
{
    public Username Username { get; private set; }

    public Organization Organization { get; private set; }

    private Manager()
    {
    }
    public Manager(
        Guid id,
        Username username,
        Organization organization)
        : base(id)
    {
        Username = username;
        Organization = organization;
    }
}