// <copyright file="CreateRfqCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateRfqCommandValidatorTests : IDisposable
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
    public async Task Validate_RequiresTheTitle()
    {
        var errors = await _harness.ValidateAsync(Valid() with { Title = " " });

        Assert.Equal(["The title field is required."], errors["title"]);
    }

    [Fact]
    public async Task Validate_RejectsTextsThatAreTooLong()
    {
        var errors = await _harness.ValidateAsync(Valid() with
        {
            Title = new string('t', 256),
            Description = new string('d', 5001),
            Incoterms = new string('i', 17),
            Notes = new string('n', 2001),
        });

        Assert.Equal(["description", "incoterms", "notes", "title"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RequiresACurrencyOfThreeCharacters()
    {
        var errors = await _harness.ValidateAsync(Valid() with { Currency = "EU" });

        Assert.Equal(["The currency code field must be 3 characters."], errors["currency_code"]);
    }

    [Fact]
    public async Task Validate_RequiresOneOfTheDeadlines()
    {
        var errors = await _harness.ValidateAsync(Valid() with { SubmissionDeadline = null, ResponseDeadline = null });

        Assert.Equal(["response_deadline", "submission_deadline"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsAResponseDeadlineInThePast()
    {
        var errors = await _harness.ValidateAsync(Valid() with { SubmissionDeadline = null, ResponseDeadline = new DateOnly(2026, 11, 30) });

        Assert.Equal(["The response deadline field must be a date after or equal to today."], errors["response_deadline"]);
    }

    [Fact]
    public async Task Validate_AcceptsAResponseDeadlineOfToday()
    {
        var errors = await _harness.ValidateAsync(Valid() with { SubmissionDeadline = null, ResponseDeadline = new DateOnly(2026, 12, 1) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsWeightsThatDoNotSumToOneHundred()
    {
        var errors = await _harness.ValidateAsync(Valid() with { EvaluationWeights = new RfqWeightsInput(50, 25, 15, null) });

        Assert.Equal(["Evaluation weights must sum to 100."], errors["evaluation_weights"]);
    }

    [Fact]
    public async Task Validate_IgnoresThePaymentWeightWhenSummingOnCreate()
    {
        var errors = await _harness.ValidateAsync(Valid() with { EvaluationWeights = new RfqWeightsInput(60, 25, 15, 40) });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RequiresTheSuppliers()
    {
        var errors = await _harness.ValidateAsync(Valid() with { SupplierIds = [] });

        Assert.Equal(["The supplier ids field is required."], errors["supplier_ids"]);
    }

    [Fact]
    public async Task Validate_RejectsASupplierThatIsNotAUuid()
    {
        var errors = await _harness.ValidateAsync(Valid() with { SupplierIds = [Guid.NewGuid(), Guid.Empty] });

        Assert.Equal(["supplier_ids.1"], errors.Keys);
    }

    [Fact]
    public async Task Validate_RequiresLinesWhenThereIsNoRequisition()
    {
        var errors = await _harness.ValidateAsync(Valid() with { Lines = [] });

        Assert.Equal(["The lines field is required when purchase requisition id is not present."], errors["lines"]);
    }

    [Fact]
    public async Task Validate_AcceptsNoLinesWhenARequisitionIsGiven()
    {
        var errors = await _harness.ValidateAsync(Valid() with { Lines = [], PurchaseRequisitionId = Guid.NewGuid() });

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_ChecksTheLines()
    {
        var errors = await _harness.ValidateAsync(Valid() with { Lines = [new RfqLineInput { Description = null, Quantity = 0m }] });

        Assert.Equal(["lines.0.description", "lines.0.quantity"], errors.Keys.Order(StringComparer.Ordinal));
    }

    internal static CreateRfqCommand Valid() => new()
    {
        Title = "Laptops",
        SubmissionDeadline = new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc),
        SupplierIds = [Guid.NewGuid()],
        Lines = [new RfqLineInput { Description = "Laptop", Quantity = 5m }],
    };
}
