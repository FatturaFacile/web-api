// <copyright file="DeclarationsOfIntentHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.DeclarationsOfIntent;

public sealed class DeclarationsOfIntentHandlersTests
{
    private readonly InMemoryRepository<DeclarationOfIntent> _declarations = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Guid _tenantId = Guid.NewGuid();

    public DeclarationsOfIntentHandlersTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);
    }

    [Fact]
    public async Task Save_CreatesADeclarationWithTheDefaultDirection()
    {
        var contact = Guid.NewGuid();

        var dto = await SaveHandler().Handle(Full(contact) with { Notes = Set<string?>("  ") }, CancellationToken.None);

        var stored = Assert.Single(_declarations.Added);
        Assert.Equal(_tenantId, stored.TenantId);
        Assert.Equal((contact, "received", 1000m, 1000m, 2026), (dto.ContactId, dto.Direction, dto.PlafondAmount, dto.ResidualAmount, dto.Year));
        Assert.Null(dto.Notes);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_RewritesAnExistingDeclaration()
    {
        var declaration = AddDeclaration();

        var dto = await SaveHandler().Handle(
            Full(Guid.NewGuid()) with { Id = declaration.Id, Direction = Set<string?>("issued"), PlafondAmount = Set<decimal?>(2500m), Notes = Set<string?>("updated") },
            CancellationToken.None);

        Assert.Equal(("issued", 2500m, "updated"), (dto.Direction, dto.PlafondAmount, dto.Notes));
        Assert.Empty(_declarations.Added);
    }

    [Fact]
    public async Task Save_UnknownDeclaration_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(Full(Guid.NewGuid()) with { Id = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Save_RefusesACeilingBelowTheConsumedAmount()
    {
        var declaration = AddDeclaration();
        declaration.Consume(900m);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            SaveHandler().Handle(Full(declaration.ContactId) with { Id = declaration.Id, PlafondAmount = Set<decimal?>(800m) }, CancellationToken.None));

        Assert.Equal(DeclarationOfIntent.PlafondBelowConsumedCode, error.Code);
    }

    [Fact]
    public async Task Save_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Get_ReturnsTheDeclaration_OrFailsWhenUnknown()
    {
        var declaration = AddDeclaration();
        var handler = new GetDeclarationOfIntentQueryHandler(_declarations, TestMapper.Create());

        var dto = await handler.Handle(new GetDeclarationOfIntentQuery(declaration.Id), CancellationToken.None);

        Assert.Equal(declaration.Id, dto.Id);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetDeclarationOfIntentQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesAnUnconsumedDeclaration_AndRefusesAConsumedOne()
    {
        var free = AddDeclaration();
        var used = AddDeclaration("12345678901234567-000002");
        used.Consume(10m);
        var handler = new DeleteDeclarationOfIntentCommandHandler(_declarations, _unitOfWork.Object);

        var deleted = await handler.Handle(new DeleteDeclarationOfIntentCommand(free.Id), CancellationToken.None);
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new DeleteDeclarationOfIntentCommand(used.Id), CancellationToken.None));

        Assert.True(deleted);
        Assert.DoesNotContain(free, _declarations.Items);
        Assert.Contains(used, _declarations.Items);
        Assert.Equal(DeclarationOfIntent.ConsumedCode, error.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteDeclarationOfIntentCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_FiltersByContactDirectionAndYear_MostRecentFirst()
    {
        var contact = Guid.NewGuid();
        var older = AddDeclaration("12345678901234567-000001", contact, receipt: new DateOnly(2026, 1, 1));
        var newer = AddDeclaration("12345678901234567-000002", contact, receipt: new DateOnly(2026, 2, 1));
        var issued = AddDeclaration("12345678901234567-000003", direction: "issued", receipt: new DateOnly(2025, 3, 1), year: 2025);
        var handler = new ListDeclarationsOfIntentQueryHandler(_declarations, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var all = await handler.Handle(new ListDeclarationsOfIntentQuery(GridRequest.Default), CancellationToken.None);
        var byContact = await handler.Handle(new ListDeclarationsOfIntentQuery(GridRequest.Default, ContactId: contact), CancellationToken.None);
        var byDirection = await handler.Handle(new ListDeclarationsOfIntentQuery(GridRequest.Default, Direction: " issued "), CancellationToken.None);
        var byYear = await handler.Handle(new ListDeclarationsOfIntentQuery(GridRequest.Default, Year: "2025"), CancellationToken.None);
        var blank = await handler.Handle(new ListDeclarationsOfIntentQuery(GridRequest.Default, Direction: " ", Year: " "), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id, issued.Id], all.Page!.Items.Select(d => d.Id));
        Assert.Equal([newer.Id, older.Id], byContact.Page!.Items.Select(d => d.Id));
        Assert.Equal([issued.Id], byDirection.Page!.Items.Select(d => d.Id));
        Assert.Equal([issued.Id], byYear.Page!.Items.Select(d => d.Id));
        Assert.Equal(3, blank.Page!.Total);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_AnswersTheColumnValuesWithoutPaging()
    {
        _ = AddDeclaration();
        var handler = new ListDeclarationsOfIntentQueryHandler(_declarations, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var result = await handler.Handle(new ListDeclarationsOfIntentQuery(GridRequest.Parse([new("grid_values", ["direction"])])), CancellationToken.None);

        Assert.Null(result.Page);
    }

    [Fact]
    public async Task Summary_TotalsTheYearPerDirection()
    {
        var received = AddDeclaration("12345678901234567-000001");
        received.Consume(250m);
        _ = AddDeclaration("12345678901234567-000002");
        _ = AddDeclaration("12345678901234567-000003", direction: "issued");
        _ = AddDeclaration("12345678901234567-000004", year: 2025);
        var handler = new GetDeclarationOfIntentSummaryQueryHandler(_declarations);

        var summary = await handler.Handle(new GetDeclarationOfIntentSummaryQuery("2026"), CancellationToken.None);

        Assert.Equal(2026, summary.Year);
        Assert.Equal((2, 2000m, 250m, 1750m), (summary.Received.Count, summary.Received.PlafondAmount, summary.Received.ConsumedAmount, summary.Received.ResidualAmount));
        Assert.Equal((1, 1000m), (summary.Issued.Count, summary.Issued.PlafondAmount));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Summary_OfAYearWithoutDeclarations_IsEmpty()
    {
        var handler = new GetDeclarationOfIntentSummaryQueryHandler(_declarations);

        var summary = await handler.Handle(new GetDeclarationOfIntentSummaryQuery("2030"), CancellationToken.None);

        Assert.Equal((0, 0m), (summary.Received.Count, summary.Issued.PlafondAmount));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static SaveDeclarationOfIntentCommand Full(Guid contact) => new()
    {
        ContactId = Set<Guid?>(contact),
        ProtocolNumber = Set<string?>("12345678901234567-000001"),
        ReceiptDate = Set<DateOnly?>(new DateOnly(2026, 1, 10)),
        Year = Set<int?>(2026),
        PlafondAmount = Set<decimal?>(1000m),
        ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
        ValidTo = Set<DateOnly?>(new DateOnly(2026, 12, 31)),
    };

    private DeclarationOfIntent AddDeclaration(string protocol = "12345678901234567-000001", Guid? contact = null, string direction = "received", DateOnly? receipt = null, int year = 2026)
    {
        var declaration = new DeclarationOfIntent(new DeclarationTerms(
            contact ?? Guid.NewGuid(),
            direction,
            protocol,
            receipt ?? new DateOnly(2026, 1, 10),
            year,
            1000m,
            new DateOnly(year, 1, 1),
            new DateOnly(year, 12, 31)));
        declaration.AssignTenant(_tenantId);
        _declarations.Items.Add(declaration);
        return declaration;
    }

    private SaveDeclarationOfIntentCommandHandler SaveHandler() => new(_declarations, _tenants.Object, _unitOfWork.Object, TestMapper.Create());
}
