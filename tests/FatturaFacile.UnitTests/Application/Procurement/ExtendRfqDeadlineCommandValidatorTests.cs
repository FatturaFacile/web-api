// <copyright file="ExtendRfqDeadlineCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ExtendRfqDeadlineCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAFutureDeadline()
    {
        var errors = await _harness.ValidateAsync(new ExtendRfqDeadlineCommand(Guid.NewGuid(), _harness.Now.AddDays(3)));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RequiresTheDeadline()
    {
        var errors = await _harness.ValidateAsync(new ExtendRfqDeadlineCommand(Guid.NewGuid(), null));

        Assert.Equal(["The submission deadline field is required."], errors["submission_deadline"]);
    }

    [Fact]
    public async Task Validate_RejectsADeadlineThatIsNotInTheFuture()
    {
        var errors = await _harness.ValidateAsync(new ExtendRfqDeadlineCommand(Guid.NewGuid(), _harness.Now));

        Assert.Equal(["The submission deadline field must be a date after now."], errors["submission_deadline"]);
    }
}
