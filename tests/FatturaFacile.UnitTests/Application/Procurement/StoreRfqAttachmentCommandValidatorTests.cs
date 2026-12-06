// <copyright file="StoreRfqAttachmentCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class StoreRfqAttachmentCommandValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAPdf()
    {
        var errors = await _harness.ValidateAsync(new StoreRfqAttachmentCommand(Guid.NewGuid(), new RfqFile("spec.PDF", "application/pdf", new byte[10])));

        Assert.Empty(errors);
    }

    [Fact]
    public async Task Validate_RequiresTheFile()
    {
        var errors = await _harness.ValidateAsync(new StoreRfqAttachmentCommand(Guid.NewGuid(), null));

        Assert.Equal(["The file field is required."], errors["file"]);
    }

    [Fact]
    public async Task Validate_RejectsAnExecutable()
    {
        var errors = await _harness.ValidateAsync(new StoreRfqAttachmentCommand(Guid.NewGuid(), new RfqFile("run.exe", "application/octet-stream", new byte[10])));

        Assert.Single(errors["file"]);
    }

    [Fact]
    public async Task Validate_RejectsAFileOverTenMegabytes()
    {
        var errors = await _harness.ValidateAsync(new StoreRfqAttachmentCommand(Guid.NewGuid(), new RfqFile("big.pdf", "application/pdf", new byte[(10240 * 1024) + 1])));

        Assert.Single(errors["file"]);
    }
}
