// <copyright file="ArubaUploadPreflightTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The checks of an invoice file before it is handed to Aruba.</summary>
public sealed class ArubaUploadPreflightTests
{
    private readonly Mock<IP7mReader> _envelope = new();
    private readonly ArubaUploadPreflight _preflight;

    /// <summary>Initializes a new instance of the <see cref="ArubaUploadPreflightTests"/> class.</summary>
    public ArubaUploadPreflightTests()
    {
        _envelope.Setup(e => e.Open(It.IsAny<ReadOnlyMemory<byte>>()))
            .Returns<ReadOnlyMemory<byte>>(content => Encoding.UTF8.GetString(content.Span) is var text && text.StartsWith('<', StringComparison.Ordinal)
                ? new P7mContent(text, null)
                : throw new BusinessRuleViolationException("not_xml", "The file is neither XML nor a readable envelope."));
        _preflight = new ArubaUploadPreflight(_envelope.Object);
    }

    /// <summary>A well named invoice passes, and the invoice is read.</summary>
    [Fact]
    public void Check_AcceptsAnInvoice()
    {
        var plain = Run(ArubaUploadKinds.PlainFile, "IT09876543210_00001.xml", Invoice("A-1"));
        var signed = Run(ArubaUploadKinds.SignedFile, "IT09876543210_00001.XML.P7M", Invoice(), skip: true, sender: " it09876543210 ");

        Assert.Empty(plain.Problems);
        Assert.Equal("A-1", plain.File!.Documents[0].Number);
        Assert.Empty(signed.Problems);
    }

    /// <summary>Each problem of the name, the content and the sender is reported.</summary>
    [Fact]
    public void Check_ReportsEveryProblem()
    {
        var name = Run(ArubaUploadKinds.PlainFile, new string('a', 51) + " é.xml.p7m", Invoice());
        var plainExtension = Run(ArubaUploadKinds.PlainFile, "a.txt", Invoice());
        var signedExtension = Run(ArubaUploadKinds.SignedFile, "a.xml", Invoice());
        var empty = Run(ArubaUploadKinds.PlainFile, "a.xml", ReadOnlyMemory<byte>.Empty);
        var binary = Run(ArubaUploadKinds.PlainFile, "a.xml", new byte[] { 1, 2, 3 });
        var other = Run(ArubaUploadKinds.PlainFile, "a.xml", "<root/>"u8.ToArray());
        var sender = Run(ArubaUploadKinds.PlainFile, "a.xml", Invoice(), sender: "99999999999");

        Assert.Equal(3, name.Problems.Count);
        Assert.Contains(".xml extension", Assert.Single(plainExtension.Problems), StringComparison.Ordinal);
        Assert.Contains(".p7m extension", Assert.Single(signedExtension.Problems), StringComparison.Ordinal);
        Assert.Equal("The file is empty.", Assert.Single(empty.Problems));
        Assert.Null(empty.File);
        Assert.Contains("neither XML", Assert.Single(binary.Problems), StringComparison.Ordinal);
        Assert.Null(binary.File);
        Assert.Single(other.Problems);
        Assert.Null(other.File);
        Assert.Contains("sender VAT", Assert.Single(sender.Problems), StringComparison.Ordinal);
        Assert.NotNull(sender.File);
    }

    /// <summary>Missing arguments are refused.</summary>
    [Fact]
    public void Check_RefusesMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => Run(null!, "a.xml", Invoice()));
        Assert.Throws<ArgumentNullException>(() => Run("signed", null!, Invoice()));
    }

    private static ReadOnlyMemory<byte> Invoice(string number = "1") =>
        Encoding.UTF8.GetBytes(ArubaSimulatedInvoiceXml.Build("IT", "01234567890", receiverFiscalCode: null, number, new DateOnly(2026, 3, 1)));

    private ArubaPreflightCheck Run(string kind, string name, ReadOnlyMemory<byte> content, bool skip = false, string? sender = null) =>
        _preflight.Check(kind, name, content, skip, sender);
}
