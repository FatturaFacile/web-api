// <copyright file="OrderCollaborationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>The calculations and input rules of the order collaboration.</summary>
public sealed class OrderCollaborationRulesTests
{
    /// <summary>Percentages need a positive current value; days need both dates.</summary>
    [Fact]
    public void Variances_AreComputedFromBothValues()
    {
        Assert.Equal("10.0000", OrderCollaborationRules.Percent(10m, 11m));
        Assert.Null(OrderCollaborationRules.Percent(0m, 11m));
        Assert.Equal(3, OrderCollaborationRules.Days(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 4)));
        Assert.Null(OrderCollaborationRules.Days(original: null, new DateOnly(2027, 1, 4)));
    }

    /// <summary>The media type follows the extension.</summary>
    /// <param name="name">The file name.</param>
    /// <param name="expected">The media type.</param>
    [Theory]
    [InlineData("a.pdf", "application/pdf")]
    [InlineData("a.PNG", "image/png")]
    [InlineData("a.jpeg", "image/jpeg")]
    [InlineData("a.txt", "text/plain")]
    [InlineData("a.zip", "application/zip")]
    [InlineData("a.dwg", "application/octet-stream")]
    public void MimeType_FollowsTheExtension(string name, string expected) =>
        Assert.Equal(expected, OrderCollaborationRules.MimeType(name));

    /// <summary>A proposal needs distinct lines with sensible values.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Proposal_RefusesBadLines()
    {
        var validator = new SubmitChangeProposalCommandValidator();
        var line = new ChangeProposalLineInput(Guid.NewGuid(), -1m, 1.23456m, DeliveryDate: null, Note: null);
        var bad = await validator.ValidateAsync(Command([line, line]));
        var empty = await validator.ValidateAsync(Command([]));
        var good = await validator.ValidateAsync(Command([line with { Quantity = 1m, UnitPrice = 1.2345m }]));

        Assert.False(bad.IsValid);
        Assert.False(empty.IsValid);
        Assert.True(good.IsValid);
    }

    /// <summary>A rejection needs a reason; an approval does not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Decision_NeedsAReasonOnlyToReject()
    {
        var validator = new DecideChangeProposalCommandValidator();

        Assert.False((await validator.ValidateAsync(new DecideChangeProposalCommand(Guid.NewGuid(), Approve: false, Reason: null))).IsValid);
        Assert.True((await validator.ValidateAsync(new DecideChangeProposalCommand(Guid.NewGuid(), Approve: true, Reason: null))).IsValid);
    }

    /// <summary>Only technical files of a known kind and a bounded size are shared.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_RefusesOtherFiles()
    {
        var validator = new UploadOrderAttachmentCommandValidator();
        var good = new UploadOrderAttachmentCommand(Guid.NewGuid(), "drawing", Title: null, PurchaseOrderLineId: null, "part.step", new byte[] { 1 });

        Assert.True((await validator.ValidateAsync(good)).IsValid);
        Assert.False((await validator.ValidateAsync(good with { FileName = "run.exe" })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Kind = "photo" })).IsValid);
        Assert.False((await validator.ValidateAsync(good with { Content = ReadOnlyMemory<byte>.Empty })).IsValid);
    }

    private static SubmitChangeProposalCommand Command(IReadOnlyList<ChangeProposalLineInput> lines) =>
        new("t", Guid.NewGuid(), new ChangeProposalInput(HeaderNote: null, lines), Client: null);
}
