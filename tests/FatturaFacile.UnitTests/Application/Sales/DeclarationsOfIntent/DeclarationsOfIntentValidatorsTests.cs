// <copyright file="DeclarationsOfIntentValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.DeclarationsOfIntent;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.DeclarationsOfIntent;

public sealed class DeclarationsOfIntentValidatorsTests
{
    private readonly InMemoryRepository<DeclarationOfIntent> _declarations = new();
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Contact _contact = new(ContactTypes.Customer, "CH");

    public DeclarationsOfIntentValidatorsTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(_tenantId);
        _contacts.Items.Add(_contact);
    }

    [Fact]
    public async Task Save_WithTheRequiredFields_IsValid() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Fact]
    public async Task Save_WithoutFields_ReportsTheRequiredOnes() =>
        Assert.Equal(
            ["contact_id", "plafond_amount", "protocol_number", "receipt_date", "valid_from", "valid_to", "year"],
            Fields(await Validate(new SaveDeclarationOfIntentCommand())));

    [Fact]
    public async Task Save_RefusesAnUnknownContactOrDirection()
    {
        Assert.Contains("contact_id", Fields(await Validate(Valid() with { ContactId = Set<Guid?>(Guid.NewGuid()) })));
        Assert.Contains("direction", Fields(await Validate(Valid() with { Direction = Set<string?>("sideways") })));
        Assert.DoesNotContain("direction", Fields(await Validate(Valid() with { Direction = Set<string?>("issued") })));
    }

    [Theory]
    [InlineData("1234567890123456-000001")]
    [InlineData("12345678901234567.000001")]
    [InlineData("12345678901234567-00001")]
    [InlineData("abcdefghijklmnopq-000001")]
    public async Task Save_RefusesAMalformedProtocol(string protocol) =>
        Assert.Contains("protocol_number", Fields(await Validate(Valid() with { ProtocolNumber = Set<string?>(protocol) })));

    [Fact]
    public async Task Save_AcceptsASlashInTheProtocol() =>
        Assert.True((await Validate(Valid() with { ProtocolNumber = Set<string?>("12345678901234567/000001") })).IsValid);

    [Fact]
    public async Task Save_RefusesAProtocolTakenForTheSameDirectionInTheTenant()
    {
        var taken = new DeclarationOfIntent(Terms("received"));
        taken.AssignTenant(_tenantId);
        _declarations.Items.Add(taken);
        var foreign = new DeclarationOfIntent(Terms("received") with { ProtocolNumber = "12345678901234567-000009" });
        foreign.AssignTenant(Guid.NewGuid());
        _declarations.Items.Add(foreign);

        Assert.Contains("protocol_number", Fields(await Validate(Valid())));
        Assert.DoesNotContain("protocol_number", Fields(await Validate(Valid() with { Direction = Set<string?>("issued") })));
        Assert.DoesNotContain("protocol_number", Fields(await Validate(Valid() with { ProtocolNumber = Set<string?>("12345678901234567-000009") })));
        Assert.DoesNotContain("protocol_number", Fields(await Validate(Valid() with { Id = taken.Id })));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public async Task Save_RefusesAYearOutOfRange(int year) =>
        Assert.Contains("year", Fields(await Validate(Valid() with { Year = Set<int?>(year) })));

    [Fact]
    public async Task Save_ChecksTheCeiling()
    {
        Assert.Contains("plafond_amount", Fields(await Validate(Valid() with { PlafondAmount = Set<decimal?>(0m) })));
        Assert.Contains("plafond_amount", Fields(await Validate(Valid() with { PlafondAmount = Set<decimal?>(10.123m) })));
        Assert.True((await Validate(Valid() with { PlafondAmount = Set<decimal?>(10.12m) })).IsValid);
    }

    [Fact]
    public async Task Save_ChecksThePeriodAndTheNotes()
    {
        Assert.Contains("valid_to", Fields(await Validate(Valid() with { ValidTo = Set<DateOnly?>(new DateOnly(2025, 12, 31)) })));
        Assert.DoesNotContain("valid_to", Fields(await Validate(Valid() with { ValidFrom = Set<DateOnly?>(null), ValidTo = Set<DateOnly?>(new DateOnly(2025, 12, 31)) })));
        Assert.Contains("notes", Fields(await Validate(Valid() with { Notes = Set<string?>(new string('n', 2001)) })));
        Assert.DoesNotContain("notes", Fields(await Validate(Valid() with { Notes = Set<string?>(new string('n', 2000)) })));
    }

    [Fact]
    public async Task List_ChecksTheFilters()
    {
        var validator = new ListDeclarationsOfIntentQueryValidator();

        Assert.True((await validator.ValidateAsync(new ListDeclarationsOfIntentQuery(GridRequest.Default))).IsValid);
        Assert.True((await validator.ValidateAsync(new ListDeclarationsOfIntentQuery(GridRequest.Default, Direction: "issued", Year: "2026"))).IsValid);
        Assert.Contains("direction", Fields(await validator.ValidateAsync(new ListDeclarationsOfIntentQuery(GridRequest.Default, Direction: "x"))));
        Assert.Contains("year", Fields(await validator.ValidateAsync(new ListDeclarationsOfIntentQuery(GridRequest.Default, Year: "abc"))));
    }

    [Fact]
    public async Task Summary_NeedsAnIntegerYearInRange()
    {
        var validator = new GetDeclarationOfIntentSummaryQueryValidator();

        Assert.True((await validator.ValidateAsync(new GetDeclarationOfIntentSummaryQuery("2026"))).IsValid);
        Assert.Contains("year", Fields(await validator.ValidateAsync(new GetDeclarationOfIntentSummaryQuery(null))));
        Assert.Contains("year", Fields(await validator.ValidateAsync(new GetDeclarationOfIntentSummaryQuery("abc"))));
        Assert.Contains("year", Fields(await validator.ValidateAsync(new GetDeclarationOfIntentSummaryQuery("1999"))));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static DeclarationTerms Terms(string direction) => new(
        Guid.NewGuid(),
        direction,
        "12345678901234567-000001",
        new DateOnly(2026, 1, 10),
        2026,
        1000m,
        new DateOnly(2026, 1, 1),
        new DateOnly(2026, 12, 31));

    private SaveDeclarationOfIntentCommand Valid() => new()
    {
        ContactId = Set<Guid?>(_contact.Id),
        ProtocolNumber = Set<string?>("12345678901234567-000001"),
        ReceiptDate = Set<DateOnly?>(new DateOnly(2026, 1, 10)),
        Year = Set<int?>(2026),
        PlafondAmount = Set<decimal?>(1000m),
        ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)),
        ValidTo = Set<DateOnly?>(new DateOnly(2026, 12, 31)),
    };

    private Task<ValidationResult> Validate(SaveDeclarationOfIntentCommand command) =>
        new SaveDeclarationOfIntentCommandValidator(_declarations, _contacts, _tenants.Object).ValidateAsync(command);
}
