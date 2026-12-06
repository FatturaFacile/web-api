// <copyright file="CreateContractCallOffCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateContractCallOffCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequiresTheDeliveryDateAndTheLines()
    {
        var errors = await _harness.ValidateAsync(new CreateContractCallOffCommand(Guid.NewGuid(), new ContractCallOffInput()));

        Assert.Equal(["expected_delivery_date", "lines"], errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task RejectsAnEmptyListOfLines()
    {
        var input = new ContractCallOffInput { ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-15"), Lines = Lines() };

        var errors = await _harness.ValidateAsync(new CreateContractCallOffCommand(Guid.NewGuid(), input));

        Assert.Equal(["The lines field must have at least 1 items."], errors["lines"]);
    }

    [Fact]
    public async Task AcceptsAValidCallOff()
    {
        var input = new ContractCallOffInput
        {
            ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-15"),
            Notes = Opt.S("Rush"),
            Lines = Lines(new ContractCallOffLineInput(Guid.NewGuid(), 5.5m, null)),
        };

        var errors = await _harness.ValidateAsync(new CreateContractCallOffCommand(Guid.NewGuid(), input));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task ReportsTheFieldsOfEveryLine()
    {
        var input = new ContractCallOffInput
        {
            ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-15"),
            Lines = Lines(
                new ContractCallOffLineInput(null, null, null),
                new ContractCallOffLineInput(Guid.NewGuid(), 0m, null),
                new ContractCallOffLineInput(Guid.NewGuid(), 1.00001m, null)),
        };

        var errors = await _harness.ValidateAsync(new CreateContractCallOffCommand(Guid.NewGuid(), input));

        Assert.Equal(
            ["lines.0.quantity_ordered", "lines.0.supplier_contract_line_id", "lines.1.quantity_ordered", "lines.2.quantity_ordered"],
            errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task RejectsTooLongNotes()
    {
        var input = new ContractCallOffInput
        {
            ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-15"),
            Notes = Opt.S(new string('n', 2001)),
            Lines = Lines(new ContractCallOffLineInput(Guid.NewGuid(), 1m, null)),
        };

        var errors = await _harness.ValidateAsync(new CreateContractCallOffCommand(Guid.NewGuid(), input));

        Assert.Equal(["notes"], errors.Keys);
    }

    private static Optional<IReadOnlyList<ContractCallOffLineInput>?> Lines(params ContractCallOffLineInput[] items) => new(items);
}
