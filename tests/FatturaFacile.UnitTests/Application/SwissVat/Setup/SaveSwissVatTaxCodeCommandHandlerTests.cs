// <copyright file="SaveSwissVatTaxCodeCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SaveSwissVatTaxCodeCommandHandlerTests
{
    private readonly InMemoryRepository<SwissVatTaxCode> _codes = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public SaveSwissVatTaxCodeCommandHandlerTests()
    {
        _ = _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Handle_CreatesACodeWithTheDefaults()
    {
        var dto = await Handler().Handle(Creation(), CancellationToken.None);

        _ = Assert.Single(_codes.Added);
        Assert.Equal(("S81", "Standard", "none", false, true, true, "2024-01-01", "8.10"), (dto.Code, dto.Name, dto.ExemptionType, dto.IsBezugsteuer, dto.IsInputTaxDeductible, dto.IsActive, dto.EffectiveFrom, dto.RatePercent));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesACodeWithEveryFieldAndTrimsTheCode()
    {
        var dto = await Handler().Handle(
            Creation() with
            {
                Code = Some<string?>(" S82 "),
                Description = Some<string?>("d"),
                ExemptionType = Some<string?>("exempt_with_deduction"),
                IsBezugsteuer = Some<bool?>(true),
                IsInputTaxDeductible = Some<bool?>(false),
                SssSectorCode = Some<string?>("x"),
                EffectiveTo = Some<DateOnly?>(new DateOnly(2025, 12, 31)),
                IsActive = Some<bool?>(false),
            },
            CancellationToken.None);

        Assert.Equal(("S82", "d", "exempt_with_deduction", true, false, "x", "2025-12-31", false), (dto.Code, dto.Description, dto.ExemptionType, dto.IsBezugsteuer, dto.IsInputTaxDeductible, dto.SssSectorCode, dto.EffectiveTo, dto.IsActive));
    }

    [Fact]
    public async Task Handle_RefusesADuplicateCode()
    {
        _ = await Handler().Handle(Creation(), CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Creation(), CancellationToken.None));

        Assert.Equal(["code"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheFieldsThatAreNotSentAndNeverChangesTheCode()
    {
        var code = AddCode();

        var dto = await Handler().Handle(new SaveSwissVatTaxCodeCommand(code.Id) { Name = Some<string?>("Renamed"), Code = Some<string?>("OTHER") }, CancellationToken.None);

        Assert.Equal(("S81", "Renamed", "8.10", "303", "2024-01-01"), (dto.Code, dto.Name, dto.RatePercent, dto.AfcBox, dto.EffectiveFrom));
    }

    [Fact]
    public async Task Handle_UpdateReplacesEveryFieldThatIsSent()
    {
        var code = AddCode();

        var dto = await Handler().Handle(
            new SaveSwissVatTaxCodeCommand(code.Id)
            {
                Description = Some<string?>("d"),
                RateType = Some<string?>("reduced"),
                ExemptionType = Some<string?>("out_of_scope"),
                RatePercent = Some<decimal?>(2.6m),
                AfcBox = Some<string?>("311"),
                IsBezugsteuer = Some<bool?>(true),
                IsInputTaxDeductible = Some<bool?>(false),
                SssSectorCode = Some<string?>("x"),
                EffectiveFrom = Some<DateOnly?>(new DateOnly(2024, 6, 1)),
                EffectiveTo = Some<DateOnly?>(new DateOnly(2024, 6, 30)),
                IsActive = Some<bool?>(false),
            },
            CancellationToken.None);

        Assert.Equal(("reduced", "out_of_scope", "2.60", "311", true, false, "x", "2024-06-01", "2024-06-30", false), (dto.RateType, dto.ExemptionType, dto.RatePercent, dto.AfcBox, dto.IsBezugsteuer, dto.IsInputTaxDeductible, dto.SssSectorCode, dto.EffectiveFrom, dto.EffectiveTo, dto.IsActive));
    }

    [Fact]
    public async Task Handle_UpdateClearsTheNullableFieldsWithNull()
    {
        var code = AddCode();
        _ = await Handler().Handle(new SaveSwissVatTaxCodeCommand(code.Id) { Description = Some<string?>("d"), SssSectorCode = Some<string?>("x"), EffectiveTo = Some<DateOnly?>(new DateOnly(2025, 1, 1)) }, CancellationToken.None);

        var dto = await Handler().Handle(new SaveSwissVatTaxCodeCommand(code.Id) { Description = Some<string?>(null), SssSectorCode = Some<string?>(null), EffectiveTo = Some<DateOnly?>(null) }, CancellationToken.None);

        Assert.Equal((null, null, null), (dto.Description, dto.SssSectorCode, dto.EffectiveTo));
    }

    [Fact]
    public async Task Handle_UpdateRefusesAnEndBeforeTheStart()
    {
        var code = AddCode();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Handler().Handle(new SaveSwissVatTaxCodeCommand(code.Id) { EffectiveTo = Some<DateOnly?>(new DateOnly(2023, 12, 31)) }, CancellationToken.None));

        Assert.Equal(["effective_to"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_UpdateOfAMissingCodeIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveSwissVatTaxCodeCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(SwissVatRefusals.TaxCodeNotFound, error.Code);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveSwissVatTaxCodeCommand Creation() => new()
    {
        Code = Some<string?>("S81"),
        Name = Some<string?>("Standard"),
        RateType = Some<string?>("standard"),
        RatePercent = Some<decimal?>(8.1m),
        AfcBox = Some<string?>("303"),
    };

    private SwissVatTaxCode AddCode()
    {
        var code = new SwissVatTaxCode("S81");
        code.Revise(new SwissVatTaxCodeValues("Standard", null, "standard", "none", 8.1m, "303", false, true, null, new DateOnly(2024, 1, 1), null, true));
        _codes.Items.Add(code);
        return code;
    }

    private SaveSwissVatTaxCodeCommandHandler Handler() => new(_codes, _unitOfWork.Object);
}
