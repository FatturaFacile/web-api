// <copyright file="DeclineRfqInvitationCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DeclineRfqInvitationCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsNoReason()
    {
        var errors = await _harness.ValidateAsync(new DeclineRfqInvitationCommand("token", null));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RejectsAReasonOverTheLimit()
    {
        var errors = await _harness.ValidateAsync(new DeclineRfqInvitationCommand("token", new string('r', 1001)));

        Assert.Equal(["reason"], errors.Keys);
    }
}
