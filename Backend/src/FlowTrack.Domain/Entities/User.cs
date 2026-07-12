using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlowTrack.Domain.Entities.Common;
using FlowTrack.Domain.Enums;
namespace FlowTrack.Domain.Entities;

public class User : Entity
{
    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string Email { get; private set; }

    public UserRole Role { get; private set; }

    public bool IsActive { get; private set; }

    public User(string firstName, string lastName, string email, UserRole role)
    {
        if(string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty.", nameof(firstName));
        if(string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty.", nameof(lastName));
        if(string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));
        if(!Enum.IsDefined(typeof(UserRole), role))
            throw new ArgumentException("Invalid user role.", nameof(role));

        Id = Guid.NewGuid();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        // TODO: Replace string Email with Email Value Object.
        Email = email.Trim();
        Role = role;
        IsActive = true;
    }
}

