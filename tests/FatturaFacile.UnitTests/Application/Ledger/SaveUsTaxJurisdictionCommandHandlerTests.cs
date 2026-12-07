// <copyright file="SaveUsTaxJurisdictionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUsTaxJurisdictionCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_CreatesAStateJurisdictionWithAnUpperCaseState()
    {
        _harness.GrantAccounting();

        var dto = await Handler().Handle(Create("US-TX", "Texas", "tx", UsTaxVocabulary.LevelState), CancellationToken.None);

        Assert.Equal(("US-TX", "Texas", "TX", "state", true), (dto.Code, dto.Name, dto.State, dto.Level, dto.IsActive));
        Assert.Empty(dto.Rates);
        _ = Assert.Single(_harness.Jurisdictions.Added);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesACountyJurisdiction()
    {
        _harness.GrantAccounting();

        var dto = await Handler().Handle(Create("CA-KERN", "Kern", "CA", UsTaxVocabulary.LevelCounty) with { County = Some<string?>("Kern") }, CancellationToken.None);

        Assert.Equal(("county", "Kern"), (dto.Level, dto.County));
    }

    [Fact]
    public async Task Handle_UpdateKeepsTheFieldsThatAreNotSent()
    {
        _harness.GrantAccounting();
        var existing = _harness.AddJurisdiction("CA-KERN", "CA", UsTaxVocabulary.LevelCounty, county: "Kern");
        var rate = _harness.AddRate(existing);

        var dto = await Handler().Handle(new SaveUsTaxJurisdictionCommand(existing.Id) { Name = Some<string?>("Kern county") }, CancellationToken.None);

        Assert.Equal(("CA-KERN", "Kern county", "Kern", true), (dto.Code, dto.Name, dto.County, dto.IsActive));
        Assert.Equal(rate.Id, Assert.Single(dto.Rates).Id);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UpdateChangesTheCodeAndDeactivates()
    {
        _harness.GrantAccounting();
        var existing = _harness.AddJurisdiction();

        var dto = await Handler().Handle(new SaveUsTaxJurisdictionCommand(existing.Id) { Code = Some<string?>("US-CA2"), IsActive = Some<bool?>(false) }, CancellationToken.None);

        Assert.Equal(("US-CA2", false), (dto.Code, dto.IsActive));
    }

    [Fact]
    public async Task Handle_UpdateWithAnExplicitNullClearsAnOptionalField()
    {
        _harness.GrantAccounting();
        var existing = _harness.AddJurisdiction(county: "Kern");

        var dto = await Handler().Handle(new SaveUsTaxJurisdictionCommand(existing.Id) { County = Some<string?>(null), City = Some<string?>("Bakersfield"), ZipPrefix = Some<string?>("93") }, CancellationToken.None);

        Assert.Equal((null, "Bakersfield", "93"), (dto.County, dto.City, dto.ZipPrefix));
    }

    [Theory]
    [InlineData("county", "county")]
    [InlineData("city", "city")]
    [InlineData("special", "zip_prefix")]
    public async Task Handle_UpdateRefusesToClearTheFieldTheLevelNeeds(string level, string field)
    {
        _harness.GrantAccounting();
        var existing = _harness.AddJurisdiction("X-1", "CA", level, county: "Kern", city: "Fresno", zipPrefix: "93");
        var command = new SaveUsTaxJurisdictionCommand(existing.Id)
        {
            County = string.Equals(field, "county", StringComparison.Ordinal) ? Some<string?>(null) : default,
            City = string.Equals(field, "city", StringComparison.Ordinal) ? Some<string?>(" ") : default,
            ZipPrefix = string.Equals(field, "zip_prefix", StringComparison.Ordinal) ? Some<string?>(null) : default,
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(command, CancellationToken.None));

        Assert.Equal([field], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_UpdateOfAMissingJurisdictionIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveUsTaxJurisdictionCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(Create("US-TX", "Texas", "TX", UsTaxVocabulary.LevelState), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUsTaxJurisdictionCommand Create(string code, string name, string state, string level) => new()
    {
        Code = Some<string?>(code),
        Name = Some<string?>(name),
        State = Some<string?>(state),
        Level = Some<string?>(level),
    };

    private SaveUsTaxJurisdictionCommandHandler Handler() => new(_harness.Access, _harness.Jurisdictions, _harness.Rates, _harness.Ledger.UnitOfWork.Object);
}
