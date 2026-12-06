// <copyright file="UpdateRfqCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class UpdateRfqCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAnEmptyUpdate()
    {
        var errors = await _harness.ValidateAsync(new UpdateRfqCommand(Guid.NewGuid()));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsBlankValuesOfTheFieldsThatAreSent()
    {
        var errors = await _harness.ValidateAsync(new UpdateRfqCommand(Guid.NewGuid())
        {
            Title = new Optional<string?>(" "),
            Currency = new Optional<string?>(null),
            SubmissionDeadline = new Optional<DateTime?>(null),
        });

        Assert.Equal(["currency_code", "submission_deadline", "title"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsTextsThatAreTooLong()
    {
        var errors = await _harness.ValidateAsync(new UpdateRfqCommand(Guid.NewGuid())
        {
            Title = new Optional<string?>(new string('t', 256)),
            Description = new string('d', 5001),
            Incoterms = new string('i', 17),
            Notes = new string('n', 2001),
            Currency = new Optional<string?>("EU"),
        });

        Assert.Equal(["currency_code", "description", "incoterms", "notes", "title"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Validate_CountsThePaymentWeightWhenSumming()
    {
        var accepted = await _harness.ValidateAsync(new UpdateRfqCommand(Guid.NewGuid()) { EvaluationWeights = new RfqWeightsInput(50, 20, 10, 20) });
        var rejected = await _harness.ValidateAsync(new UpdateRfqCommand(Guid.NewGuid()) { EvaluationWeights = new RfqWeightsInput(60, 25, 15, 20) });

        Assert.Empty(accepted);
        Assert.Equal(["evaluation_weights"], rejected.Keys);
    }

    [Fact]
    public async Task Validate_RejectsAnEmptySupplierListAndInvalidSuppliers()
    {
        var empty = await _harness.ValidateAsync(new UpdateRfqCommand(Guid.NewGuid()) { SupplierIds = [] });
        var invalid = await _harness.ValidateAsync(new UpdateRfqCommand(Guid.NewGuid()) { SupplierIds = [Guid.Empty] });

        Assert.Equal(["The supplier ids field must have at least 1 items."], empty["supplier_ids"]);
        Assert.Equal(["supplier_ids.0"], invalid.Keys);
    }

    [Fact]
    public async Task Validate_ChecksTheLinesThatAreSent()
    {
        var errors = await _harness.ValidateAsync(new UpdateRfqCommand(Guid.NewGuid()) { Lines = [new RfqLineInput { Quantity = -1m }] });

        Assert.Equal(["lines.0.description", "lines.0.quantity"], errors.Keys.Order(StringComparer.Ordinal));
    }
}
