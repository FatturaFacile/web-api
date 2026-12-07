// <copyright file="SaveUsTaxNexusCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUsTaxNexusCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_CreatesANexus()
    {
        _harness.GrantAccounting();

        var dto = await Handler().Handle(
            new SaveUsTaxNexusCommand
            {
                State = Some<string?>("tx"),
                NexusType = Some<string?>("economic"),
                EstablishedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)),
                EndedOn = Some<DateOnly?>(new DateOnly(2026, 6, 30)),
                RegistrationNumber = Some<string?>("REG-1"),
                SalesThreshold = Some<decimal?>(100_000m),
                TransactionsThreshold = Some<int?>(200),
            },
            CancellationToken.None);

        Assert.Equal(("TX", "economic", "2026-01-01", "2026-06-30", "REG-1", "100000.00", 200), (dto.State, dto.NexusType, dto.EstablishedOn, dto.EndedOn, dto.RegistrationNumber, dto.SalesThreshold, dto.TransactionsThreshold));
        _ = Assert.Single(_harness.Nexuses.Added);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesANexusWithoutOptionalFields()
    {
        _harness.GrantAccounting();

        var dto = await Handler().Handle(new SaveUsTaxNexusCommand { State = Some<string?>("CA"), NexusType = Some<string?>("physical"), EstablishedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)) }, CancellationToken.None);

        Assert.Equal((null, null, null, null), (dto.EndedOn, dto.RegistrationNumber, dto.SalesThreshold, dto.TransactionsThreshold));
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheFieldsThatAreNotSent()
    {
        _harness.GrantAccounting();
        var nexus = _harness.AddNexus("CA", "2025-01-01", "2025-12-31");

        var dto = await Handler().Handle(new SaveUsTaxNexusCommand(nexus.Id) { NexusType = Some<string?>("affiliate") }, CancellationToken.None);

        Assert.Equal(("CA", "affiliate", "2025-01-01", "2025-12-31"), (dto.State, dto.NexusType, dto.EstablishedOn, dto.EndedOn));
    }

    [Fact]
    public async Task Handle_UpdateWithExplicitNullsClearsTheOptionalFields()
    {
        _harness.GrantAccounting();
        var nexus = _harness.AddNexus("CA", "2025-01-01", "2025-12-31");

        var dto = await Handler().Handle(
            new SaveUsTaxNexusCommand(nexus.Id)
            {
                EndedOn = Some<DateOnly?>(null),
                RegistrationNumber = Some<string?>(null),
                SalesThreshold = Some<decimal?>(5m),
                TransactionsThreshold = Some<int?>(3),
                EstablishedOn = Some<DateOnly?>(new DateOnly(2025, 2, 1)),
            },
            CancellationToken.None);

        Assert.Equal((null, null, "5.00", 3, "2025-02-01"), (dto.EndedOn, dto.RegistrationNumber, dto.SalesThreshold, dto.TransactionsThreshold, dto.EstablishedOn));
    }

    [Fact]
    public async Task Handle_UpdateRefusesAnEndBeforeTheStart()
    {
        _harness.GrantAccounting();
        var nexus = _harness.AddNexus("CA", "2025-01-01", "2025-12-31");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new SaveUsTaxNexusCommand(nexus.Id) { EstablishedOn = Some<DateOnly?>(new DateOnly(2026, 1, 1)) }, CancellationToken.None));

        Assert.Equal(["ended_on"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_UpdateOfAMissingNexusIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveUsTaxNexusCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new SaveUsTaxNexusCommand(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private SaveUsTaxNexusCommandHandler Handler() => new(_harness.Access, _harness.Nexuses, _harness.Ledger.UnitOfWork.Object);
}
