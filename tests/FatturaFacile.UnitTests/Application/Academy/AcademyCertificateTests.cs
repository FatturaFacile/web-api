// <copyright file="AcademyCertificateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Academy.Certificates;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;

namespace FatturaFacile.UnitTests.Application.Academy;

public sealed class AcademyCertificateTests
{
    [Fact]
    public async Task Verify_DisclosesOnlyWhatIsPrinted()
    {
        var harness = new AcademyHarness();
        var track = harness.AddTrack("t");
        _ = harness.AddCertificate(track);
        var handler = Verify(harness, harness.Tracks);

        var result = await handler.Handle(new VerifyAcademyCertificateQuery(" aca-code ", "de"), default);
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new VerifyAcademyCertificateQuery("nope", null), default));

        Assert.Equal(new AcademyCertificateVerificationDto(true, "ACA-CODE", "Ada (Lovelace)", "t", "t DE", 100, AcademyHarness.Now), result);
        Assert.Equal(AcademyErrors.CertificateNotFound, unknown.Code);
    }

    [Fact]
    public async Task Verify_ReadsATrackOfTheTenantAndNeedsItToExist()
    {
        var harness = new AcademyHarness();
        var own = harness.AddTrack("own");
        own.AssignTenant(harness.Tenant.Id);
        _ = harness.AddCertificate(own);
        var handler = Verify(harness, new InMemoryRepository<AcademyLearningTrack>());

        var result = await handler.Handle(new VerifyAcademyCertificateQuery("ACA-CODE", null), default);
        harness.Tracks.Items.Clear();

        Assert.Equal("own", result.TrackCode);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new VerifyAcademyCertificateQuery("ACA-CODE", null), default));
        Assert.False((await new VerifyAcademyCertificateQueryValidator().ValidateAsync(new VerifyAcademyCertificateQuery("c", "es"))).IsValid);
    }

    [Fact]
    public async Task Download_RendersTheCertificateOfTheCallerOnly()
    {
        var harness = new AcademyHarness();
        var track = harness.AddTrack("t");
        _ = harness.AddCertificate(track, "ACA-OTHER", Guid.NewGuid());
        var encoder = new Mock<IQrCodeEncoder>();
        var matrix = new QrCodeMatrix(21);
        matrix.Set(0, 0, true);
        encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(matrix);
        var handler = new DownloadAcademyCertificateQueryHandler(harness.Learner, harness.Certificates, harness.Tracks, encoder.Object);
        var query = new DownloadAcademyCertificateQuery(track.Id, "https://api.test/verify/", "en");

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(query, default));
        _ = harness.AddCertificate(track);
        var file = await handler.Handle(query, default);

        Assert.Equal(AcademyErrors.TrackNotCompleted, missing.Code);
        Assert.Equal("academy-certificate-ACA-CODE.pdf", file.FileName);
        var text = Encoding.Latin1.GetString(file.Content.Span);
        Assert.StartsWith("%PDF-1.4", text, StringComparison.Ordinal);
        Assert.Contains(@"(Ada \(Lovelace\))", text, StringComparison.Ordinal);
        Assert.Contains("(https://api.test/verify/ACA-CODE)", text, StringComparison.Ordinal);
        encoder.Verify(e => e.Encode("https://api.test/verify/ACA-CODE"), Times.Once);

        harness.Tracks.Items.Clear();
        var noTrack = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(query, default));
        Assert.Equal(AcademyErrors.TrackNotFound, noTrack.Code);
        Assert.True((await new DownloadAcademyCertificateQueryValidator().ValidateAsync(query)).IsValid);
    }

    [Fact]
    public void Writer_ShrinksLongLinesAndReplacesUnsupportedCharacters()
    {
        var content = AcademyCertificatePdfWriter.Write([new CertificateLine(new string('W', 200) + "中\\é", 20, 100)], new QrCodeMatrix(21));

        var text = Encoding.Latin1.GetString(content);
        Assert.Contains("?\\\\é) Tj", text, StringComparison.Ordinal);
        Assert.DoesNotContain("/F1 20 Tf", text, StringComparison.Ordinal);
        Assert.EndsWith("%%EOF\n", text, StringComparison.Ordinal);
    }

    private static VerifyAcademyCertificateQueryHandler Verify(AcademyHarness harness, InMemoryRepository<AcademyLearningTrack> shared) =>
        new(new InMemoryCrossTenantReader<AcademyCertificate>(harness.Certificates), shared, new InMemoryCrossTenantReader<AcademyLearningTrack>(harness.Tracks));
}
