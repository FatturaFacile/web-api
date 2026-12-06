// <copyright file="SaveFreeTradeAgreementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.TradeAgreements;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.TradeAgreements;

public sealed class SaveFreeTradeAgreementCommandHandlerTests
{
    private readonly InMemoryRepository<FreeTradeAgreement> _agreements = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutId_CreatesTheAgreementWithEveryField()
    {
        var command = new SaveFreeTradeAgreementCommand
        {
            Code = Set<string?>("EU-CH"),
            Name = Set<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["en"] = "EU Switzerland" }),
            PartnerCountries = Set<IReadOnlyList<string>?>(["IT", "CH"]),
            ValueThresholdEur = Set<decimal?>(6000m),
            ValueThresholdChf = Set<decimal?>(6500m),
            ProofTypes = Set<IReadOnlyList<string>?>(["EUR.1", "ATR"]),
            SupportsApprovedExporter = Set<bool?>(true),
            SupportsRex = Set<bool?>(true),
            DeclarationTemplates = Set<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["en"] = "With" }),
            DeclarationTemplatesNoAuth = Set<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["en"] = "Without" }),
            Notes = Set<string?>("notes"),
            IsActive = Set<bool?>(false),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_agreements.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("EU-CH", dto.Code);
        Assert.Equal("EU Switzerland", dto.Name["en"]);
        Assert.Equal(["IT", "CH"], dto.PartnerCountries);
        Assert.Equal(6000m, dto.ValueThresholdEur);
        Assert.Equal(6500m, dto.ValueThresholdChf);
        Assert.Equal(["EUR.1", "ATR"], dto.ProofTypes);
        Assert.True(dto.SupportsApprovedExporter);
        Assert.True(dto.SupportsRex);
        Assert.Equal("With", dto.DeclarationTemplates["en"]);
        Assert.Equal("Without", dto.DeclarationTemplatesNoAuth["en"]);
        Assert.Equal("notes", dto.Notes);
        Assert.False(dto.IsActive);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithoutId_AndOnlyTheCode_CreatesTheDefaults()
    {
        var dto = await CreateHandler().Handle(new SaveFreeTradeAgreementCommand { Code = Set<string?>("A") }, CancellationToken.None);

        Assert.True(dto.IsActive);
        Assert.False(dto.SupportsRex);
        Assert.False(dto.SupportsApprovedExporter);
    }

    [Fact]
    public async Task Handle_WithId_RecodesAndKeepsUnsuppliedFields()
    {
        var existing = new FreeTradeAgreement("OLD");
        existing.SetNotes("keep");

        var dto = await CreateHandler(existing).Handle(new SaveFreeTradeAgreementCommand(existing.Id) { Code = Set<string?>("NEW") }, CancellationToken.None);

        Assert.Equal("NEW", dto.Code);
        Assert.Equal("keep", dto.Notes);
        Assert.Empty(_agreements.Added);
    }

    [Fact]
    public async Task Handle_WithIdAndNoFields_ChangesNothing()
    {
        var existing = new FreeTradeAgreement("OLD");

        var dto = await CreateHandler(existing).Handle(new SaveFreeTradeAgreementCommand(existing.Id), CancellationToken.None);

        Assert.Equal("OLD", dto.Code);
    }

    [Fact]
    public async Task Handle_PartialThresholds_MergeWithTheStoredValues()
    {
        var existing = new FreeTradeAgreement("A");
        existing.SetThresholds(1m, 2m);

        var dto = await CreateHandler(existing).Handle(new SaveFreeTradeAgreementCommand(existing.Id) { ValueThresholdChf = Set<decimal?>(null) }, CancellationToken.None);

        Assert.Equal(1m, dto.ValueThresholdEur);
        Assert.Null(dto.ValueThresholdChf);
    }

    [Fact]
    public async Task Handle_PartialExporterSupport_MergesWithTheStoredFlags()
    {
        var existing = new FreeTradeAgreement("A");
        existing.SetExporterSupport(true, true);
        var handler = CreateHandler(existing);

        var onlyRex = await handler.Handle(new SaveFreeTradeAgreementCommand(existing.Id) { SupportsRex = Set<bool?>(false) }, CancellationToken.None);
        var onlyApproved = await handler.Handle(new SaveFreeTradeAgreementCommand(existing.Id) { SupportsApprovedExporter = Set<bool?>(null) }, CancellationToken.None);

        Assert.True(onlyRex.SupportsApprovedExporter);
        Assert.False(onlyRex.SupportsRex);
        Assert.False(onlyApproved.SupportsApprovedExporter);
        Assert.False(onlyApproved.SupportsRex);
    }

    [Fact]
    public async Task Handle_NullIsActive_RestoresTheDefault()
    {
        var existing = new FreeTradeAgreement("A");
        existing.SetActive(false);

        var dto = await CreateHandler(existing).Handle(new SaveFreeTradeAgreementCommand(existing.Id) { IsActive = Set<bool?>(null) }, CancellationToken.None);

        Assert.True(dto.IsActive);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SaveFreeTradeAgreementCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private SaveFreeTradeAgreementCommandHandler CreateHandler(params FreeTradeAgreement[] existing)
    {
        foreach (var agreement in existing)
        {
            _agreements.Items.Add(agreement);
        }

        return new SaveFreeTradeAgreementCommandHandler(_agreements, _unitOfWork.Object, TestMapper.Create());
    }
}
