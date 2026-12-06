// <copyright file="SaveCustomsTaricCodeCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.CustomsTaric;

public sealed class SaveCustomsTaricCodeCommandHandlerTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private static readonly DateOnly To = new(2026, 12, 31);
    private readonly InMemoryRepository<CustomsTaricCode> _codes = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutId_CreatesTheCodeWithEveryField()
    {
        var command = new SaveCustomsTaricCodeCommand
        {
            Code = Set<string?>("12345678"),
            Level = Set<string?>("HS6"),
            Chapter = Set<string?>("99"),
            Description = Set<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["en"] = "Horses" }),
            SupplementaryUnit = Set<string?>("kg"),
            DutyRateNotes = Set<string?>("notes"),
            IsActive = Set<bool?>(false),
            ValidFrom = Set<DateOnly?>(From),
            ValidTo = Set<DateOnly?>(To),
            DutyRatePercent = Set<decimal?>(3.5m),
            DutySpecificAmount = Set<decimal?>(10m),
            DutySpecificCurrency = Set<string?>("EUR"),
            DutySpecificUnit = Set<string?>("100 kg"),
            Measures = Set<IReadOnlyList<TaricMeasureInput>?>([new TaricMeasureInput("DUTY", "CH", 2m, From, To, "REG")]),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_codes.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("12345678", dto.Code);
        Assert.Equal("HS6", dto.Level);
        Assert.Equal("99", dto.Chapter);
        Assert.Equal("Horses", dto.Description["en"]);
        Assert.Equal("kg", dto.SupplementaryUnit);
        Assert.Equal("notes", dto.DutyRateNotes);
        Assert.False(dto.IsActive);
        Assert.Equal(From, dto.ValidFrom);
        Assert.Equal(To, dto.ValidTo);
        Assert.Equal(3.5m, dto.DutyRatePercent);
        Assert.Equal(10m, dto.DutySpecificAmount);
        Assert.Equal("EUR", dto.DutySpecificCurrency);
        Assert.Equal("100 kg", dto.DutySpecificUnit);
        var measure = Assert.Single(dto.Measures);
        Assert.Equal(new TaricMeasure("DUTY", "CH", 2m, From, To, "REG"), measure);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithoutId_AndOnlyTheCode_DerivesTheDefaults()
    {
        var dto = await CreateHandler().Handle(new SaveCustomsTaricCodeCommand { Code = Set<string?>("1234567890") }, CancellationToken.None);

        Assert.Equal("TARIC10", dto.Level);
        Assert.Equal("12", dto.Chapter);
        Assert.True(dto.IsActive);
        Assert.Empty(dto.Measures);
        Assert.Empty(dto.Description);
    }

    [Fact]
    public async Task Handle_WithId_RecodesAndKeepsUnsuppliedFields()
    {
        var existing = new CustomsTaricCode("123456");
        existing.SetSupplementaryUnit("kg");
        var handler = CreateHandler(existing);

        var dto = await handler.Handle(new SaveCustomsTaricCodeCommand(existing.Id) { Code = Set<string?>("12345678") }, CancellationToken.None);

        Assert.Equal("12345678", dto.Code);
        Assert.Equal("CN8", dto.Level);
        Assert.Equal("kg", dto.SupplementaryUnit);
        Assert.Empty(_codes.Added);
    }

    [Fact]
    public async Task Handle_WithIdAndNoFields_ChangesNothing()
    {
        var existing = new CustomsTaricCode("123456");

        var dto = await CreateHandler(existing).Handle(new SaveCustomsTaricCodeCommand(existing.Id), CancellationToken.None);

        Assert.Equal("123456", dto.Code);
    }

    [Fact]
    public async Task Handle_NullablePayloadValues_ResetTheFields()
    {
        var existing = new CustomsTaricCode("123456");
        existing.SetValidity(From, To);
        existing.SetDutyRatePercent(5m);
        existing.SetSpecificDuty(1m, "EUR", "kg");
        existing.SetMeasures([new TaricMeasure("X")]);
        var command = new SaveCustomsTaricCodeCommand(existing.Id)
        {
            IsActive = Set<bool?>(null),
            ValidFrom = Set<DateOnly?>(null),
            ValidTo = Set<DateOnly?>(null),
            DutyRatePercent = Set<decimal?>(null),
            DutySpecificAmount = Set<decimal?>(null),
            DutySpecificCurrency = Set<string?>(null),
            DutySpecificUnit = Set<string?>(null),
            Measures = Set<IReadOnlyList<TaricMeasureInput>?>(null),
            SupplementaryUnit = Set<string?>(null),
            DutyRateNotes = Set<string?>(null),
        };

        var dto = await CreateHandler(existing).Handle(command, CancellationToken.None);

        Assert.True(dto.IsActive);
        Assert.Null(dto.ValidFrom);
        Assert.Null(dto.ValidTo);
        Assert.Null(dto.DutyRatePercent);
        Assert.Null(dto.DutySpecificAmount);
        Assert.Null(dto.DutySpecificCurrency);
        Assert.Null(dto.DutySpecificUnit);
        Assert.Empty(dto.Measures);
    }

    [Fact]
    public async Task Handle_PartialValidity_MergesWithTheStoredWindow()
    {
        var existing = new CustomsTaricCode("123456");
        existing.SetValidity(From, To);
        var newTo = To.AddDays(5);

        var dto = await CreateHandler(existing).Handle(new SaveCustomsTaricCodeCommand(existing.Id) { ValidTo = Set<DateOnly?>(newTo) }, CancellationToken.None);

        Assert.Equal(From, dto.ValidFrom);
        Assert.Equal(newTo, dto.ValidTo);
    }

    [Fact]
    public async Task Handle_PartialSpecificDuty_MergesWithTheStoredDuty()
    {
        var existing = new CustomsTaricCode("123456");
        existing.SetSpecificDuty(1m, "EUR", "kg");

        var dto = await CreateHandler(existing).Handle(new SaveCustomsTaricCodeCommand(existing.Id) { DutySpecificAmount = Set<decimal?>(7m) }, CancellationToken.None);

        Assert.Equal(7m, dto.DutySpecificAmount);
        Assert.Equal("EUR", dto.DutySpecificCurrency);
        Assert.Equal("kg", dto.DutySpecificUnit);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SaveCustomsTaricCodeCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private SaveCustomsTaricCodeCommandHandler CreateHandler(params CustomsTaricCode[] existing)
    {
        foreach (var code in existing)
        {
            _codes.Items.Add(code);
        }

        return new SaveCustomsTaricCodeCommandHandler(_codes, _unitOfWork.Object, TestMapper.Create());
    }
}
