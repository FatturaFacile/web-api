// <copyright file="MoveLedgerAccountCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class MoveLedgerAccountCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsARootMove()
    {
        var result = await new MoveLedgerAccountCommandValidator(_harness.Accounts).ValidateAsync(new MoveLedgerAccountCommand(Guid.NewGuid(), null));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsAnExistingParent()
    {
        var parent = _harness.AddAccount("1");

        var result = await new MoveLedgerAccountCommandValidator(_harness.Accounts).ValidateAsync(new MoveLedgerAccountCommand(Guid.NewGuid(), parent.Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownParent()
    {
        var result = await new MoveLedgerAccountCommandValidator(_harness.Accounts).ValidateAsync(new MoveLedgerAccountCommand(Guid.NewGuid(), Guid.NewGuid()));

        Assert.Equal([LedgerErrors.ParentField], result.Errors.Select(e => e.PropertyName));
    }
}
