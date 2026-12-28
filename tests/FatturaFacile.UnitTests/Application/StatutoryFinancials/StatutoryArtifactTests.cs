// <copyright file="StatutoryArtifactTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Infrastructure.StatutoryFinancials;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.StatutoryFinancials;

public sealed class StatutoryArtifactTests
{
    [Fact]
    public void Verifier_AcceptsTheStoredPdfAndRejectsAChangedOne()
    {
        var pdf = SimplePdfWriter.Write("Title", ["Line"]);
        var hash = ArtifactVerifier.Hash(pdf);

        var intact = ArtifactVerifier.Verify(pdf, ArtifactVerifier.PdfMimeType, hash, pdf.LongLength);
        var altered = ArtifactVerifier.Verify([.. pdf, 1], ArtifactVerifier.PdfMimeType, hash, pdf.LongLength);

        Assert.True(intact.Compliant);
        Assert.Equal("integrity", intact.Profile);
        Assert.Equal(["content_hash", "content_size", "pdf_structure"], intact.Checks.Select(c => c.Id));
        Assert.False(altered.Compliant);
        Assert.All(altered.Checks, c => Assert.False(c.Passed));
    }

    [Theory]
    [InlineData("<a/>", true)]
    [InlineData("<a>", false)]
    [InlineData("<!DOCTYPE a [<!ENTITY b \"c\">]><a>&b;</a>", false)]
    public void Verifier_ChecksThatTheXmlIsWellFormed(string xml, bool expected)
    {
        var bytes = Encoding.UTF8.GetBytes(xml);

        var result = ArtifactVerifier.Verify(bytes, ArtifactVerifier.XmlMimeType, ArtifactVerifier.Hash(bytes), bytes.LongLength);

        Assert.Equal(expected, result.Compliant);
        Assert.Equal("xml_well_formed", result.Checks[2].Id);
    }

    [Fact]
    public void Names_KeepOnlyLettersDigitsAndDashes() =>
        Assert.Equal("xbrl-fy-2026-etc.xml", ArtifactNames.File("xml", "XBRL", "FY/2026\"..\\..etc"));

    [Fact]
    public async Task Store_KeepsContentInsideItsDirectory()
    {
        var root = Path.Combine(Path.GetTempPath(), "sfs-" + Guid.NewGuid().ToString("N"));
        var store = new FileSystemStatutoryFileStore(Options.Create(new StatutoryStorageOptions { Directory = root }));
        try
        {
            await store.SaveAsync("t/d/file.bin", new byte[] { 1, 2, 3 }, CancellationToken.None);

            Assert.Equal([1, 2, 3], await store.ReadAsync("t/d/file.bin", CancellationToken.None));
            Assert.Null(await store.ReadAsync("t/d/missing.bin", CancellationToken.None));
            _ = await Assert.ThrowsAnyAsync<Exception>(() => store.SaveAsync("../outside.bin", new byte[] { 1 }, CancellationToken.None));
        }
        finally
        {
            if (Directory.Exists(root))
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }
}
