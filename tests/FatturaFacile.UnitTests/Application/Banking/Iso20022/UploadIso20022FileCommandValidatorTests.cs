// <copyright file="UploadIso20022FileCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;

namespace FatturaFacile.UnitTests.Application.Banking.Iso20022;

public sealed class UploadIso20022FileCommandValidatorTests
{
    private readonly UploadIso20022FileCommandValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsAnXmlFile()
    {
        var result = await _validator.ValidateAsync(new UploadIso20022FileCommand("file.xml", "<a/>", "true"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresAnXmlFile()
    {
        var missing = await _validator.ValidateAsync(new UploadIso20022FileCommand(null, null));
        var wrongType = await _validator.ValidateAsync(new UploadIso20022FileCommand("file.txt", "<a/>"));

        Assert.Equal(["file"], missing.Errors.Select(e => e.PropertyName));
        Assert.Equal(["file"], wrongType.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Validate_RejectsANonBooleanAutoReconcile()
    {
        var result = await _validator.ValidateAsync(new UploadIso20022FileCommand("file.xml", "<a/>", "maybe"));

        Assert.Equal(["auto_reconcile"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Validate_RefusesAnyPaymentBatchBecauseTheBatchesAreNotPorted()
    {
        var invalid = await _validator.ValidateAsync(new UploadIso20022FileCommand("file.xml", "<a/>", PaymentBatchId: "x"));
        var unknown = await _validator.ValidateAsync(new UploadIso20022FileCommand("file.xml", "<a/>", PaymentBatchId: Guid.NewGuid().ToString()));

        Assert.Equal("The payment batch id field must be a valid UUID.", Assert.Single(invalid.Errors).ErrorMessage);
        Assert.Equal("The selected payment batch id is invalid.", Assert.Single(unknown.Errors).ErrorMessage);
        Assert.Equal("payment_batch_id", unknown.Errors[0].PropertyName);
    }
}
