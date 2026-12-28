// <copyright file="SignatureTrustListsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.Infrastructure;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The trusted lists of the validator: their state, the synchronisation, the validator verdicts and the callback payload.</summary>
public sealed class SignatureTrustListsTests
{
    private readonly InMemoryRepository<SignatureTrustList> _lists = new();
    private readonly InMemoryRepository<SignatureTrustAnchor> _anchors = new();
    private readonly Mock<ITrustListFetcher> _fetcher = new();
    private readonly FakeClock _clock = new();

    /// <summary>A list that was never read shows no date and no anchors.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Status_ListsEverySource_AlsoTheOnesNeverRead()
    {
        var status = await Service().StatusAsync(default);

        Assert.Equal(SignatureTrustSources.All, status.Sources.Select(s => s.Source));
        Assert.All(status.Sources, s =>
        {
            Assert.Null(s.LastStatus);
            Assert.Null(s.LastSyncedAt);
            Assert.Equal(0, s.AnchorCount);
        });
        Assert.Equal(0, status.TotalAnchors);
    }

    /// <summary>A synchronisation adds the anchors, keeps the ones that are still listed, drops the others and skips what is not a certificate.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_ReplacesTheAnchorsOfTheList()
    {
        using var first = SignatureTestCertificates.SelfSigned("First");
        using var second = SignatureTestCertificates.SelfSigned("Second");
        using var third = SignatureTestCertificates.SelfSigned("Third");
        var service = Service();
        _ = _fetcher.Setup(f => f.FetchAsync("eu", It.IsAny<CancellationToken>())).ReturnsAsync(
        [
            new TrustListCertificate(first.RawData, "http://uri.etsi.org/TrstSvc/Svctype/CA/QC", "Provider A"),
            new TrustListCertificate(second.RawData, ServiceType: null, ProviderName: null),
            new TrustListCertificate(second.RawData, "duplicate", "Provider B"),
            new TrustListCertificate(new byte[] { 1, 2, 3 }, "garbage", "Provider C"),
        ]);

        var one = await service.SyncAsync(["eu"], default);

        Assert.Equal(new SignatureTrustSyncResult(1, 0), one);
        Assert.Equal(2, _anchors.Items.Count);
        Assert.Equal("ok", Assert.Single(_lists.Items).LastStatus);
        Assert.Equal(2, Assert.Single(_lists.Items).AnchorCount);
        Assert.Equal("Provider A", _anchors.Items.Single(a => string.Equals(a.Subject, first.Subject, StringComparison.Ordinal)).ProviderName);
        Assert.Equal(_clock.GetUtcNow().UtcDateTime, Assert.Single(_lists.Items).LastSyncedAt);

        _ = _fetcher.Setup(f => f.FetchAsync("eu", It.IsAny<CancellationToken>())).ReturnsAsync(
        [
            new TrustListCertificate(second.RawData, "http://uri.etsi.org/TrstSvc/Svctype/TSA/QTST", "Provider B2"),
            new TrustListCertificate(third.RawData, ServiceType: null, ProviderName: null),
        ]);
        var two = await service.SyncAsync(["eu"], default);

        Assert.Equal(1, two.Synced);
        Assert.Equal([second.Subject, third.Subject], [.. _anchors.Items.Select(a => a.Subject).Order(StringComparer.Ordinal)]);
        Assert.Equal("Provider B2", _anchors.Items.Single(a => string.Equals(a.Subject, second.Subject, StringComparison.Ordinal)).ProviderName);
        Assert.Single(_lists.Items);
        _ = Assert.Single(_lists.Updated);
        Assert.Equal(2, (await service.StatusAsync(default)).Sources.Single(s => string.Equals(s.Source, "eu", StringComparison.Ordinal)).AnchorCount);
    }

    /// <summary>A list that fails keeps its anchors, records the failure and does not stop the others.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_AFailure_KeepsTheAnchorsAndIsRecorded()
    {
        using var certificate = SignatureTestCertificates.SelfSigned("Kept");
        var service = Service();
        _ = _fetcher.Setup(f => f.FetchAsync("eu", It.IsAny<CancellationToken>())).ReturnsAsync([new TrustListCertificate(certificate.RawData, null, null)]);
        _ = _fetcher.Setup(f => f.FetchAsync("ch", It.IsAny<CancellationToken>())).ThrowsAsync(new UpstreamFailureException("signature_trust_list_unreachable", new string('x', 800)));
        _ = await service.SyncAsync(["eu"], default);
        _ = _fetcher.Setup(f => f.FetchAsync("eu", It.IsAny<CancellationToken>())).ThrowsAsync(new UpstreamFailureException("down"));

        var result = await service.SyncAsync(["eu", "ch"], default);

        Assert.Equal(new SignatureTrustSyncResult(0, 2), result);
        Assert.Single(_anchors.Items);
        var eu = _lists.Items.Single(l => string.Equals(l.Source, "eu", StringComparison.Ordinal));
        var ch = _lists.Items.Single(l => string.Equals(l.Source, "ch", StringComparison.Ordinal));
        Assert.Equal("failed", eu.LastStatus);
        Assert.Equal("down", eu.LastMessage);
        Assert.Equal(1, eu.AnchorCount);
        Assert.Equal(500, ch.LastMessage!.Length);
    }

    /// <summary>Only the anchors that have not expired are handed to the validator.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ValidAnchors_SkipsTheExpiredOnes()
    {
        using var live = SignatureTestCertificates.SelfSigned("Live");
        using var open = SignatureTestCertificates.SelfSigned("Open");
        using var dead = SignatureTestCertificates.SelfSigned("Dead");
        _anchors.Items.Add(Anchor(live, _clock.GetUtcNow().UtcDateTime.AddDays(10)));
        _anchors.Items.Add(Anchor(open, notAfter: null));
        _anchors.Items.Add(Anchor(dead, _clock.GetUtcNow().UtcDateTime.AddDays(-1)));

        var valid = await Service().ValidAnchorsAsync(default);

        Assert.Equal(2, valid.Count);
        Assert.DoesNotContain(valid, der => der.AsSpan().SequenceEqual(dead.RawData));
    }

    /// <summary>The command reads every list, or only the one named, and fails with 502 when none could be read.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SyncCommand_ReadsAllOrOneList_AndFailsWhenNoneWorked()
    {
        using var certificate = SignatureTestCertificates.SelfSigned("Handler");
        var unitOfWork = new Mock<IUnitOfWork>();
        _ = unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new SyncSignatureTrustListsCommandHandler(Service(), unitOfWork.Object);
        _ = _fetcher.Setup(f => f.FetchAsync("eu", It.IsAny<CancellationToken>())).ReturnsAsync([new TrustListCertificate(certificate.RawData, null, null)]);
        _ = _fetcher.Setup(f => f.FetchAsync("ch", It.IsAny<CancellationToken>())).ThrowsAsync(new UpstreamFailureException("no"));

        var all = await handler.Handle(new SyncSignatureTrustListsCommand(Source: null), default);
        var failed = await Assert.ThrowsAsync<UpstreamFailureException>(() => handler.Handle(new SyncSignatureTrustListsCommand("ch"), default));

        Assert.Equal(1, all.TotalAnchors);
        Assert.Equal("failed", all.Sources.Single(s => string.Equals(s.Source, "ch", StringComparison.Ordinal)).LastStatus);
        Assert.Equal("signature_trust_list_sync_failed", failed.Code);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Service().SyncAsync(null!, default));
    }

    /// <summary>The list query hands back the state.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ListQuery_ReturnsTheState()
    {
        var handler = new ListSignatureTrustListsQueryHandler(Service());

        var status = await handler.Handle(new ListSignatureTrustListsQuery(), default);

        Assert.Equal(2, status.Sources.Count);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    /// <summary>The source of a synchronisation must be a known list; none means all.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SyncValidator_AcceptsKnownSourcesOnly()
    {
        var validator = new SyncSignatureTrustListsCommandValidator();

        Assert.True((await validator.ValidateAsync(new SyncSignatureTrustListsCommand(null))).IsValid);
        Assert.True((await validator.ValidateAsync(new SyncSignatureTrustListsCommand("eu"))).IsValid);
        var bad = await validator.ValidateAsync(new SyncSignatureTrustListsCommand("us"));
        Assert.Equal("source", Assert.Single(bad.Errors).PropertyName);
    }

    /// <summary>The validator needs a file of an accepted type and size.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ValidatorQuery_NeedsAnAcceptedFile()
    {
        var validator = new ValidateSignatureFileQueryValidator();

        Assert.True((await validator.ValidateAsync(new ValidateSignatureFileQuery("a.pdf", new byte[] { 1 }))).IsValid);
        Assert.False((await validator.ValidateAsync(new ValidateSignatureFileQuery("a.pdf", File: null))).IsValid);
        Assert.False((await validator.ValidateAsync(new ValidateSignatureFileQuery("a.txt", new byte[] { 1 }))).IsValid);
        Assert.False((await validator.ValidateAsync(new ValidateSignatureFileQuery(null, new byte[] { 1 }))).IsValid);
        Assert.False((await validator.ValidateAsync(new ValidateSignatureFileQuery("a.pdf", new byte[ValidateSignatureFileQueryValidator.MaxBytes + 1]))).IsValid);
    }

    /// <summary>The verdict follows the worst signature: unreadable, none, invalid, indeterminate or valid.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ValidatorHandler_GivesTheVerdict()
    {
        var inspector = new Mock<ISignedDocumentInspector>();
        var handler = new ValidateSignatureFileQueryHandler(Service(), inspector.Object, _clock);
        var good = Signature(SignatureIntegrity.Valid, trustedBy: "CA", validAtSigning: true);

        Assert.Equal("unreadable", (await Run(handler, inspector, new SignedDocumentInspection([], "bad"))).Status);
        Assert.Equal("no_signature", (await Run(handler, inspector, new SignedDocumentInspection([], null))).Status);
        Assert.Equal("invalid", (await Run(handler, inspector, new SignedDocumentInspection([good, Signature(SignatureIntegrity.Invalid, "CA", true)], null))).Status);
        Assert.Equal("indeterminate", (await Run(handler, inspector, new SignedDocumentInspection([good, Signature(SignatureIntegrity.Valid, null, true)], null))).Status);
        Assert.Equal("indeterminate", (await Run(handler, inspector, new SignedDocumentInspection([Signature(SignatureIntegrity.Valid, "CA", false)], null))).Status);
        Assert.Equal("indeterminate", (await Run(handler, inspector, new SignedDocumentInspection([Signature(SignatureIntegrity.Unverifiable, "CA", true)], null))).Status);
        var valid = await Run(handler, inspector, new SignedDocumentInspection([good], null));
        Assert.Equal("valid", valid.Status);
        Assert.Equal("pades", valid.Format);
        Assert.Equal("a.pdf", valid.FileName);
        Assert.Equal(64, valid.Sha256.Length);
        Assert.True(Assert.Single(valid.Signatures).Trusted);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    /// <summary>The callback names the envelope and the event in the usual fields, and maps the events to a status.</summary>
    [Fact]
    public void WebhookPayload_ReadsTheUsualFields()
    {
        var plain = SignatureWebhookPayload.Parse(/*lang=json,strict*/ """{"envelope_id":" ext-1 ","status":"COMPLETED"}"""u8.ToArray());
        var numeric = SignatureWebhookPayload.Parse(/*lang=json,strict*/ """{"id":42,"event":"declined"}"""u8.ToArray());
        var camel = SignatureWebhookPayload.Parse(/*lang=json,strict*/ """{"envelopeId":"x","event_type":"viewed"}"""u8.ToArray());
        var blankFirst = SignatureWebhookPayload.Parse(/*lang=json,strict*/ """{"envelope_id":"  ","external_id":"y","type":"expired"}"""u8.ToArray());

        Assert.Equal(new SignatureWebhookPayload("ext-1", "completed"), plain);
        Assert.Equal("42", numeric!.ExternalId);
        Assert.Equal("y", blankFirst!.ExternalId);
        Assert.Equal("completed", plain!.TargetStatus());
        Assert.Equal("declined", numeric.TargetStatus());
        Assert.Null(camel!.TargetStatus());
        Assert.Equal("expired", blankFirst.TargetStatus());
        Assert.Equal("cancelled", new SignatureWebhookPayload("a", "voided").TargetStatus());
        Assert.Null(new SignatureWebhookPayload("a", Event: null).TargetStatus());
        Assert.Null(SignatureWebhookPayload.Parse("[]"u8.ToArray()));
        Assert.Null(SignatureWebhookPayload.Parse("{}"u8.ToArray()));
        Assert.Null(SignatureWebhookPayload.Parse(/*lang=json,strict*/ """{"id":true,"envelope_id":null}"""u8.ToArray()));
        Assert.Null(SignatureWebhookPayload.Parse("not json"u8.ToArray()));
        Assert.Null(SignatureWebhookPayload.Parse(ReadOnlyMemory<byte>.Empty));
    }

    private static InspectedSignature Signature(string integrity, string? trustedBy, bool validAtSigning) =>
        new("CN=Signer", "CN=CA", "01", "ab", NotBefore: null, NotAfter: null, SigningTime: null, integrity, IntegrityMessage: null, trustedBy, validAtSigning);

    private static SignatureTrustAnchor Anchor(X509Certificate2 certificate, DateTime? notAfter) => new()
    {
        Source = "eu",
        Thumbprint = Convert.ToHexStringLower(SHA256.HashData(certificate.RawData)),
        Subject = certificate.Subject,
        CertificateBase64 = Convert.ToBase64String(certificate.RawData),
        NotAfter = notAfter,
    };

    private static async Task<SignatureValidationDto> Run(ValidateSignatureFileQueryHandler handler, Mock<ISignedDocumentInspector> inspector, SignedDocumentInspection inspection)
    {
        _ = inspector
            .Setup(i => i.Inspect(It.IsAny<ReadOnlyMemory<byte>>(), "pades", It.IsAny<IReadOnlyCollection<byte[]>>(), It.IsAny<DateTime>()))
            .Returns(inspection);
        return await handler.Handle(new ValidateSignatureFileQuery("dir/a.pdf", new byte[] { 1, 2, 3 }), default);
    }

    private SignatureTrustLists Service() => new(_lists, _anchors, _fetcher.Object, _clock);

    private sealed class FakeClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);
    }
}
