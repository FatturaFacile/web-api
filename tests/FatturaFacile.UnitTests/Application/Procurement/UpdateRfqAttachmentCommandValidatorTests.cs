// <copyright file="UpdateRfqAttachmentCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class UpdateRfqAttachmentCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Validate_AcceptsTheFlag(bool visible)
    {
        var errors = await _harness.ValidateAsync(new UpdateRfqAttachmentCommand(Guid.NewGuid(), Guid.NewGuid(), visible));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RequiresTheFlag()
    {
        var errors = await _harness.ValidateAsync(new UpdateRfqAttachmentCommand(Guid.NewGuid(), Guid.NewGuid(), null));

        Assert.Equal(["The is visible to suppliers field is required."], errors["is_visible_to_suppliers"]);
    }
}
