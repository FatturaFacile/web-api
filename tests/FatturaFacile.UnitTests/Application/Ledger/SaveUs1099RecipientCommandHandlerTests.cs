// <copyright file="SaveUs1099RecipientCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUs1099RecipientCommandHandlerTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Handle_CreatesARecipientWithTheDefaults()
    {
        _harness.GrantAccounting();

        var dto = await Handler().Handle(new SaveUs1099RecipientCommand { Name = Some<string?>("Acme") }, CancellationToken.None);

        Assert.Equal(("Acme", "ein", "1099-NEC", false, null), (dto.Name, dto.TinType, dto.DefaultForm, dto.IsExempt, dto.TinLast4));
        var stored = Assert.Single(_harness.Recipients.Added);
        Assert.Null(stored.Tin);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesARecipientWithEveryField()
    {
        _harness.GrantAccounting();
        var contact = Guid.NewGuid();

        var dto = await Handler().Handle(
            new SaveUs1099RecipientCommand
            {
                Name = Some<string?>("Acme"),
                BusinessName = Some<string?>("Acme LLC"),
                ContactId = Some<Guid?>(contact),
                TinType = Some<string?>("ssn"),
                Tin = Some<string?>("123-45-6789"),
                AddressLine = Some<string?>("1 Main St"),
                City = Some<string?>("Austin"),
                State = Some<string?>("tx"),
                Zip = Some<string?>("78701"),
                DefaultForm = Some<string?>("1099-MISC"),
                IsExempt = Some<bool?>(true),
                W9ReceivedOn = Some<DateOnly?>(new DateOnly(2026, 1, 5)),
            },
            CancellationToken.None);

        Assert.Equal((contact, "Acme LLC", "ssn", "6789", "TX", "1099-MISC", true, "2026-01-05"), (dto.ContactId, dto.BusinessName, dto.TinType, dto.TinLast4, dto.State, dto.DefaultForm, dto.IsExempt, dto.W9ReceivedOn));
        Assert.Equal("enc(123-45-6789)", Assert.Single(_harness.Recipients.Added).Tin);
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheFieldsThatAreNotSent()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient("Acme");
        recipient.Relocate("1 Main St", "Austin", "TX", "78701");

        var dto = await Handler().Handle(new SaveUs1099RecipientCommand(recipient.Id) { Name = Some<string?>("Beta") }, CancellationToken.None);

        Assert.Equal(("Beta", "ein", "1099-NEC", "1 Main St", "Austin", "TX", "78701", "6789"), (dto.Name, dto.TinType, dto.DefaultForm, dto.AddressLine, dto.City, dto.State, dto.Zip, dto.TinLast4));
        Assert.Equal("enc(12-3456789)", recipient.Tin);
    }

    [Fact]
    public async Task Handle_UpdateChangesTheSuppliedFieldsAndIgnoresTheContact()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient("Acme");

        var dto = await Handler().Handle(
            new SaveUs1099RecipientCommand(recipient.Id)
            {
                ContactId = Some<Guid?>(Guid.NewGuid()),
                BusinessName = Some<string?>("Acme LLC"),
                TinType = Some<string?>("ssn"),
                Tin = Some<string?>("987654321"),
                State = Some<string?>("ny"),
                DefaultForm = Some<string?>("1099-MISC"),
                IsExempt = Some<bool?>(true),
                W9ReceivedOn = Some<DateOnly?>(new DateOnly(2026, 2, 2)),
            },
            CancellationToken.None);

        Assert.Equal((null, "Acme LLC", "ssn", "4321", "NY", "1099-MISC", true, "2026-02-02"), (dto.ContactId, dto.BusinessName, dto.TinType, dto.TinLast4, dto.State, dto.DefaultForm, dto.IsExempt, dto.W9ReceivedOn));
        Assert.Equal("enc(987654321)", recipient.Tin);
    }

    [Fact]
    public async Task Handle_UpdateWithExplicitNullsClearsTheOptionalFields()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient("Acme");
        recipient.Relocate("1 Main St", "Austin", "TX", "78701");

        var dto = await Handler().Handle(
            new SaveUs1099RecipientCommand(recipient.Id)
            {
                Tin = Some<string?>(null),
                BusinessName = Some<string?>(null),
                AddressLine = Some<string?>(null),
                City = Some<string?>(null),
                State = Some<string?>(null),
                Zip = Some<string?>(null),
                W9ReceivedOn = Some<DateOnly?>(null),
            },
            CancellationToken.None);

        Assert.Equal((null, null, null, null, null, null, null), (dto.TinLast4, dto.BusinessName, dto.AddressLine, dto.City, dto.State, dto.Zip, dto.W9ReceivedOn));
        Assert.Null(recipient.Tin);
    }

    [Fact]
    public async Task Handle_UpdateOfAMissingRecipientIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveUs1099RecipientCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new SaveUs1099RecipientCommand(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private SaveUs1099RecipientCommandHandler Handler() => new(_harness.Access, _harness.Recipients, _harness.Protector.Object, _harness.Ledger.UnitOfWork.Object);
}
