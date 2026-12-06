// <copyright file="CreateRfqFromRequisitionsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateRfqFromRequisitionsCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsACompleteRequest()
    {
        var errors = await _harness.ValidateAsync(Valid());

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RequiresTheRequisitionsTheSuppliersAndTheDeadline()
    {
        var errors = await _harness.ValidateAsync(new CreateRfqFromRequisitionsCommand());

        Assert.Equal(["purchase_requisition_ids", "submission_deadline", "supplier_ids", "title"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsIdentifiersThatAreNotUuids()
    {
        var errors = await _harness.ValidateAsync(Valid() with
        {
            PurchaseRequisitionIds = [Guid.Empty],
            LineIds = [Guid.Empty],
            SupplierIds = [Guid.Empty],
        });

        Assert.Equal(["line_ids.0", "purchase_requisition_ids.0", "supplier_ids.0"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsAnEmptyLineIdList()
    {
        var errors = await _harness.ValidateAsync(Valid() with { LineIds = [] });

        Assert.Equal(["The line ids field must have at least 1 items."], errors["line_ids"]);
    }

    [Fact]
    public async Task Validate_RejectsTextsThatAreTooLongAndABadCurrency()
    {
        var errors = await _harness.ValidateAsync(Valid() with
        {
            Title = new string('t', 256),
            Description = new string('d', 5001),
            Incoterms = new string('i', 17),
            Notes = new string('n', 2001),
            Currency = "EURO",
        });

        Assert.Equal(["currency_code", "description", "incoterms", "notes", "title"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsWeightsThatDoNotSumToOneHundred()
    {
        var errors = await _harness.ValidateAsync(Valid() with { EvaluationWeights = new RfqWeightsInput(10, 10, 10, null) });

        Assert.Equal(["evaluation_weights"], errors.Keys);
    }

    private static CreateRfqFromRequisitionsCommand Valid() => new()
    {
        PurchaseRequisitionIds = [Guid.NewGuid()],
        Title = "Consolidated",
        SubmissionDeadline = new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc),
        SupplierIds = [Guid.NewGuid()],
    };
}
