// <copyright file="SupplierContractValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierContractValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_RequiresTheIdentityAndThePeriod()
    {
        var errors = await _harness.ValidateAsync(new CreateSupplierContractCommand(new SupplierContractInput()));

        Assert.Equal(["contract_number", "contract_type", "ends_at", "starts_at", "supplier_id", "title"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_AcceptsAValidContract()
    {
        var supplier = _harness.AddSupplier();
        var input = Valid(supplier.Id) with
        {
            Status = Opt.S("active"),
            TotalCommittedAmount = ProcurementOpt.M(1000m),
            ConsumedAmount = ProcurementOpt.M(0m),
            MinimumSpendAmount = ProcurementOpt.M(100m),
            AlertThresholdPercent = ProcurementOpt.M(100m),
            Currency = Opt.S("CHF"),
            PaymentTermsCode = Opt.S("NET30"),
            Incoterms = Opt.S("EXW"),
        };

        var errors = await _harness.ValidateAsync(new CreateSupplierContractCommand(input));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Create_RejectsAnUnknownSupplier()
    {
        var errors = await _harness.ValidateAsync(new CreateSupplierContractCommand(Valid(Guid.NewGuid())));

        Assert.Equal(["The selected supplier id is invalid."], errors["supplier_id"]);
    }

    [Fact]
    public async Task Create_ChecksTheVocabulariesAndRanges()
    {
        var supplier = _harness.AddSupplier();
        var input = Valid(supplier.Id) with
        {
            ContractNumber = Opt.S(new string('n', 101)),
            Title = Opt.S(new string('t', 256)),
            ContractType = Opt.S("other"),
            Status = Opt.S("gone"),
            TotalCommittedAmount = ProcurementOpt.M(-1m),
            ConsumedAmount = ProcurementOpt.M(-1m),
            MinimumSpendAmount = ProcurementOpt.M(-1m),
            AlertThresholdPercent = ProcurementOpt.M(0m),
            Currency = Opt.S("EU"),
            PaymentTermsCode = Opt.S(new string('p', 51)),
            Incoterms = Opt.S("ZZZ"),
        };

        var errors = await _harness.ValidateAsync(new CreateSupplierContractCommand(input));

        Assert.Equal(
            ["alert_threshold_percent", "consumed_amount", "contract_number", "contract_type", "currency", "incoterms", "minimum_spend_amount", "payment_terms_code", "status", "title", "total_committed_amount"],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_AlertThresholdAboveOneHundredIsRejected()
    {
        var supplier = _harness.AddSupplier();

        var errors = await _harness.ValidateAsync(new CreateSupplierContractCommand(Valid(supplier.Id) with { AlertThresholdPercent = ProcurementOpt.M(100.5m) }));

        Assert.Equal(["The alert threshold percent field must be between 1 and 100."], errors["alert_threshold_percent"]);
    }

    [Fact]
    public async Task Create_RejectsAPeriodThatEndsBeforeItStarts()
    {
        var supplier = _harness.AddSupplier();

        var errors = await _harness.ValidateAsync(new CreateSupplierContractCommand(Valid(supplier.Id) with { EndsAt = ProcurementOpt.Day("2025-12-31") }));

        Assert.Equal(["The ends at field must be a date after or equal to starts at."], errors["ends_at"]);
    }

    [Fact]
    public async Task Update_AcceptsAnEmptyPayload()
    {
        var errors = await _harness.ValidateAsync(new UpdateSupplierContractCommand(Guid.NewGuid(), new SupplierContractInput()));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Update_ChecksTheOneSidedPeriodAgainstTheStoredDates()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);

        var endBeforeStart = await _harness.ValidateAsync(new UpdateSupplierContractCommand(contract.Id, new SupplierContractInput { EndsAt = ProcurementOpt.Day("2025-06-30") }));
        var startAfterEnd = await _harness.ValidateAsync(new UpdateSupplierContractCommand(contract.Id, new SupplierContractInput { StartsAt = ProcurementOpt.Day("2027-01-01") }));
        var fine = await _harness.ValidateAsync(new UpdateSupplierContractCommand(contract.Id, new SupplierContractInput { EndsAt = ProcurementOpt.Day("2027-06-30") }));
        var unknown = await _harness.ValidateAsync(new UpdateSupplierContractCommand(Guid.NewGuid(), new SupplierContractInput { EndsAt = ProcurementOpt.Day("2025-06-30") }));

        Assert.Contains("ends_at", endBeforeStart.Keys);
        Assert.Contains("ends_at", startAfterEnd.Keys);
        Assert.Empty(fine);
        Assert.Empty(unknown);
    }

    [Fact]
    public async Task Update_RefusesAnExplicitNullOnTheFieldsThatAlwaysHaveAValue()
    {
        var input = new SupplierContractInput
        {
            ContractNumber = Opt.S(" "),
            Title = Opt.S(null),
            ContractType = Opt.S(null),
            Status = Opt.S(null),
            StartsAt = ProcurementOpt.Day(null),
            EndsAt = ProcurementOpt.Day(null),
        };

        var errors = await _harness.ValidateAsync(new UpdateSupplierContractCommand(Guid.NewGuid(), input));

        Assert.Equal(["contract_number", "contract_type", "ends_at", "starts_at", "status", "title"], errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The starts at field must be a valid date."], errors["starts_at"]);
        Assert.Equal(["The status field must be a string."], errors["status"]);
    }

    [Fact]
    public async Task Update_NullableAmountsMayBeCleared()
    {
        var input = new SupplierContractInput { TotalCommittedAmount = ProcurementOpt.M(null), MinimumSpendAmount = ProcurementOpt.M(null), AlertThresholdPercent = ProcurementOpt.M(null) };

        var errors = await _harness.ValidateAsync(new UpdateSupplierContractCommand(Guid.NewGuid(), input));

        Assert.Empty(errors);
    }

    private static SupplierContractInput Valid(Guid supplier) => new()
    {
        SupplierId = ProcurementOpt.G(supplier),
        ContractNumber = Opt.S("C-1"),
        Title = Opt.S("Master"),
        ContractType = Opt.S("framework"),
        StartsAt = ProcurementOpt.Day("2026-01-01"),
        EndsAt = ProcurementOpt.Day("2026-12-31"),
    };
}
