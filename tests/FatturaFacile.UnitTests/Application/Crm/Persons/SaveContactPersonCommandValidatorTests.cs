// <copyright file="SaveContactPersonCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Persons;
using FatturaFacile.Domain.Crm;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Persons;

public sealed class SaveContactPersonCommandValidatorTests
{
    private readonly SaveContactPersonCommandValidator _validator = new();

    [Fact]
    public async Task Create_RequiresTheLastName()
    {
        var result = await _validator.ValidateAsync(new SaveContactPersonCommand(Guid.NewGuid()));

        Assert.Equal(["last_name"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Update_WithoutFields_Passes()
    {
        var result = await _validator.ValidateAsync(new SaveContactPersonCommand(Guid.NewGuid(), Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Update_PresentNullLastName_Fails()
    {
        var result = await _validator.ValidateAsync(new SaveContactPersonCommand(Guid.NewGuid(), Guid.NewGuid()) { LastName = Set<string?>(null) });

        Assert.Equal(["last_name"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Fields_AreCheckedForLengthRoleAndEmail()
    {
        var command = new SaveContactPersonCommand(Guid.NewGuid())
        {
            FirstName = Set<string?>(new string('f', ContactPerson.NameMaxLength + 1)),
            LastName = Set<string?>(new string('l', ContactPerson.NameMaxLength + 1)),
            JobTitle = Set<string?>(new string('j', ContactPerson.NameMaxLength + 1)),
            Role = Set<string?>("boss"),
            Email = Set<string?>("nope"),
            Phone = Set<string?>(new string('1', ContactPerson.PhoneMaxLength + 1)),
            Mobile = Set<string?>(new string('2', ContactPerson.PhoneMaxLength + 1)),
            Language = Set<string?>("toolong"),
        };

        var result = await _validator.ValidateAsync(command);

        var names = result.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var field in new[] { "first_name", "last_name", "job_title", "role", "email", "phone", "mobile", "language" })
        {
            Assert.Contains(field, names);
        }

        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The email field must be a valid email address.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ValidCommand_Passes()
    {
        var command = new SaveContactPersonCommand(Guid.NewGuid())
        {
            LastName = Set<string?>("Doe"),
            Role = Set<string?>(ContactPersonRoles.Sales),
            Email = Set<string?>("a@b.ch"),
            Language = Set<string?>(null),
        };

        Assert.True((await _validator.ValidateAsync(command)).IsValid);
    }
}
