// <copyright file="UpdateLineCompetenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

public sealed class UpdateLineCompetenceTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);
    private static readonly DateOnly End = new(2026, 12, 31);

    private readonly PassiveInvoicesHarness _harness = new();
    private readonly UpdateLineCompetenceCommandValidator _validator = new();

    [Fact]
    public async Task Handle_SetsThePeriodOfTheLine()
    {
        var invoice = _harness.AddInvoice();
        var line = _harness.AddLine(invoice);

        var dto = await Handler().Handle(new UpdateLineCompetenceCommand(invoice.Id, line.Id, Start, End), CancellationToken.None);

        Assert.Equal(Start, dto.CompetenceStartDate);
        Assert.Equal(End, dto.CompetenceEndDate);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ClearsThePeriodWithoutDates()
    {
        var invoice = _harness.AddInvoice();
        var line = _harness.AddLine(invoice);
        line.SetCompetence(Start, End);

        var dto = await Handler().Handle(new UpdateLineCompetenceCommand(invoice.Id, line.Id, null, null), CancellationToken.None);

        Assert.Null(dto.CompetenceStartDate);
        Assert.Null(dto.CompetenceEndDate);
    }

    [Fact]
    public async Task Handle_UnknownDocument_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new UpdateLineCompetenceCommand(Guid.NewGuid(), Guid.NewGuid(), Start, End), CancellationToken.None));

    [Fact]
    public async Task Handle_UnknownLine_IsNotFound()
    {
        var invoice = _harness.AddInvoice();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new UpdateLineCompetenceCommand(invoice.Id, Guid.NewGuid(), Start, End), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_LineOfAnotherDocument_IsNotFound()
    {
        var invoice = _harness.AddInvoice();
        var other = _harness.AddInvoice(number: "F-2");
        var foreign = _harness.AddLine(other);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new UpdateLineCompetenceCommand(invoice.Id, foreign.Id, Start, End), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Validate_AcceptsAFullPeriodAndNoPeriod()
    {
        Assert.True(_validator.Validate(new UpdateLineCompetenceCommand(Guid.Empty, Guid.Empty, Start, End)).IsValid);
        Assert.True(_validator.Validate(new UpdateLineCompetenceCommand(Guid.Empty, Guid.Empty, Start, Start)).IsValid);
        Assert.True(_validator.Validate(new UpdateLineCompetenceCommand(Guid.Empty, Guid.Empty, null, null)).IsValid);
    }

    [Fact]
    public void Validate_RequiresTheStartWhenTheEndIsGiven()
    {
        var error = Assert.Single(_validator.Validate(new UpdateLineCompetenceCommand(Guid.Empty, Guid.Empty, null, End)).Errors);

        Assert.Equal("competence_start_date", error.PropertyName);
    }

    [Fact]
    public void Validate_RequiresTheEndWhenTheStartIsGiven()
    {
        var error = Assert.Single(_validator.Validate(new UpdateLineCompetenceCommand(Guid.Empty, Guid.Empty, Start, null)).Errors);

        Assert.Equal("competence_end_date", error.PropertyName);
    }

    [Fact]
    public void Validate_RefusesAnEndBeforeTheStart()
    {
        var error = Assert.Single(_validator.Validate(new UpdateLineCompetenceCommand(Guid.Empty, Guid.Empty, End, Start)).Errors);

        Assert.Equal("competence_end_date", error.PropertyName);
    }

    private UpdateLineCompetenceCommandHandler Handler() => new(_harness.Invoices, _harness.Lines, _harness.UnitOfWork.Object, _harness.Mapper);
}
