// <copyright file="SignatureRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Globalization;
using System.Text;
using AutoMapper;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the electronic signature module: statuses, policy, documents, tokens, the pen analysis, the audit chain and the validators.</summary>
public sealed class SignatureRulesTests
{
    /// <summary>The statuses know when an envelope is open or over and who may act.</summary>
    [Fact]
    public void Statuses_TellOpenFinalAndActing()
    {
        Assert.True(SignatureEnvelopeStatuses.IsOpen(SignatureEnvelopeStatuses.Pending));
        Assert.True(SignatureEnvelopeStatuses.IsOpen(SignatureEnvelopeStatuses.PartiallySigned));
        Assert.False(SignatureEnvelopeStatuses.IsOpen(SignatureEnvelopeStatuses.Draft));
        foreach (var final in new[] { "completed", "declined", "expired", "cancelled" })
        {
            Assert.True(SignatureEnvelopeStatuses.IsFinal(final));
        }

        Assert.False(SignatureEnvelopeStatuses.IsFinal(SignatureEnvelopeStatuses.Pending));
        Assert.True(SignatureRecipientStatuses.CanAct(SignatureRecipientStatuses.Pending));
        Assert.True(SignatureRecipientStatuses.CanAct(SignatureRecipientStatuses.Viewed));
        Assert.True(SignatureRecipientStatuses.CanAct(SignatureRecipientStatuses.Signing));
        Assert.False(SignatureRecipientStatuses.CanAct(SignatureRecipientStatuses.Waiting));
        Assert.True(SignatureRecipientRoles.Acts(SignatureRecipientRoles.Witness));
        Assert.False(SignatureRecipientRoles.Acts(SignatureRecipientRoles.CcRecipient));
        Assert.Equal(2, SignatureRoutingModes.All.Count);
        Assert.Contains("native", SignatureProviders.All);
        Assert.Equal(7, SignableTypes.All.Count);
        Assert.Equal(7, SignatureAuthMethods.All.Count);
        Assert.Equal(3, SignatureJurisdictions.All.Count);
        Assert.Equal(21, SignatureAuditEvents.All.Count);
    }

    /// <summary>A stronger tier satisfies a weaker one, never the other way round.</summary>
    [Fact]
    public void Levels_AreRanked()
    {
        Assert.True(SignatureLevels.Satisfies("FEQ", "FES"));
        Assert.True(SignatureLevels.Satisfies("FEA", "FEA"));
        Assert.False(SignatureLevels.Satisfies("FES", "FEA"));
        Assert.Equal(0, SignatureLevels.Rank("none"));
    }

    /// <summary>The policy asks for more as the amount of a purchase order grows and always asks for a qualified signature on a contract.</summary>
    [Fact]
    public void Policy_ChoosesTheMinimumTier()
    {
        Assert.Equal("FEQ", SignaturePolicy.MinimumLevel("employment_contract", null));
        Assert.Equal("FES", SignaturePolicy.MinimumLevel("purchase_order", 4999.99m));
        Assert.Equal("FES", SignaturePolicy.MinimumLevel("purchase_order", null));
        Assert.Equal("FEA", SignaturePolicy.MinimumLevel("purchase_order", 5000m));
        Assert.Equal("FEQ", SignaturePolicy.MinimumLevel("purchase_order", 25000m));
        Assert.Equal("FES", SignaturePolicy.MinimumLevel("quote", 1_000_000m));
        Assert.Equal("FES", SignaturePolicy.MinimumLevel("upload", 1_000_000m));
    }

    /// <summary>PDF is PAdES, XML is XAdES, anything else is CAdES, and each has its extension and media type.</summary>
    [Fact]
    public void Documents_FollowTheirFormat()
    {
        Assert.Equal("pades", SignatureDocuments.FormatOf("a.bin", "%PDF-1.7"u8));
        Assert.Equal("xades", SignatureDocuments.FormatOf("a.bin", "  <?xml version=\"1.0\"?><a/>"u8));
        Assert.Equal("xades", SignatureDocuments.FormatOf("INVOICE.XML", "<a/>"u8));
        Assert.Equal("cades", SignatureDocuments.FormatOf("a.docx", "PK"u8));
        Assert.Equal("p7m", SignatureDocuments.Extension("cades"));
        Assert.Equal("xml", SignatureDocuments.Extension("xades"));
        Assert.Equal("pdf", SignatureDocuments.Extension("pades"));
        Assert.Equal("bin", SignatureDocuments.OriginalExtension("cades"));
        Assert.Equal("xml", SignatureDocuments.OriginalExtension("xades"));
        Assert.Equal("pdf", SignatureDocuments.OriginalExtension("pades"));
        Assert.Equal("application/pdf", SignatureDocuments.ContentType("pades"));
        Assert.Equal("application/octet-stream", SignatureDocuments.ContentType("cades"));
        Assert.Throws<ArgumentNullException>(() => SignatureDocuments.FormatOf(null!, default));
    }

    /// <summary>The hash is the lowercase SHA-256 and the code has four groups of five that survive typing.</summary>
    [Fact]
    public void Documents_HashCodesAndSlugs()
    {
        Assert.Equal("e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855", SignatureDocuments.Sha256([]));
        var code = SignatureDocuments.NewVerificationCode();
        Assert.Matches("^[A-Z0-9]{5}(-[A-Z0-9]{5}){3}$", code);
        Assert.Equal(code, SignatureDocuments.NormalizeCode(" " + code.Replace('-', ' ').ToLowerInvariant() + " "));
        Assert.Null(SignatureDocuments.NormalizeCode("ABC"));
        Assert.Null(SignatureDocuments.NormalizeCode(null));
        Assert.Equal("contratto-di-locazione-2028", SignatureDocuments.Slug("Contratto di Locazione, 2028!"));
        Assert.Equal("document", SignatureDocuments.Slug("   "));
        Assert.Equal("cafe", SignatureDocuments.Slug("Café"));
    }

    /// <summary>A token has 48 characters, only its hash is compared and a one-time code keeps its leading zeros.</summary>
    [Fact]
    public void Tokens_AreUnguessable()
    {
        var token = SignatureTokens.New();
        Assert.Equal(48, token.Length);
        Assert.NotEqual(token, SignatureTokens.New());
        Assert.Equal(SignatureTokens.Hash("a"), SignatureTokens.Hash("a"));
        Assert.NotEqual(SignatureTokens.Hash("a"), SignatureTokens.Hash("b"));
        Assert.Equal(64, SignatureTokens.Hash("a").Length);
        Assert.Matches("^[0-9]{6}$", SignatureTokens.NewCode());
        Assert.Throws<ArgumentNullException>(() => SignatureTokens.Hash(null!));
    }

    /// <summary>The middle of a mobile number is hidden.</summary>
    [Fact]
    public void PhoneHint_HidesTheMiddle()
    {
        Assert.Null(PublicSigningPresenter.PhoneHint(null));
        Assert.Null(PublicSigningPresenter.PhoneHint(string.Empty));
        Assert.Equal("+417••••••67", PublicSigningPresenter.PhoneHint("+41791234567"));
        Assert.Equal("+41", PublicSigningPresenter.PhoneHint("+41"));
        Assert.Equal("+4179", PublicSigningPresenter.PhoneHint("+4179"));
        Assert.Equal("+417\u202267", PublicSigningPresenter.PhoneHint("+417967"));
    }

    /// <summary>The pen measures give the duration, the path, the speeds, the pressure and the tilt.</summary>
    [Fact]
    public void Analyzer_MeasuresTheWriting()
    {
        GraphometricPoint[] points =
        [
            new(0, 0, 0.2, 0, 0, 10, 0),
            new(3, 4, 0.4, 10, 0, 0, 10),
            new(6, 8, 0.6, 30, 0, null, null),
            new(100, 100, 0.8, 40, 1, null, null),
            new(103, 104, 1.0, 40, 1, null, null),
            new(106, 108, 0.0, 50, 1, null, null),
        ];

        var features = GraphometricAnalyzer.Features(points);

        Assert.Equal(6, features.Points);
        Assert.Equal(2, features.Strokes);
        Assert.Equal(50, features.DurationMs);
        Assert.Equal(20m, (decimal)features.PathLength);
        Assert.Equal(0.5m, (decimal)features.PeakSpeed);
        Assert.True(features.AverageSpeed > 0);
        Assert.True(features.AverageAcceleration > 0);
        Assert.Equal(0.5m, (decimal)features.AveragePressure);
        Assert.Equal(1m, (decimal)features.PeakPressure);
        Assert.Equal(10m, (decimal)features.AverageTilt);
        var empty = GraphometricAnalyzer.Features([]);
        Assert.Equal(0, empty.DurationMs);
        Assert.Equal(0d, empty.AveragePressure);
        Assert.Equal(0d, empty.AverageSpeed);
        var metadata = GraphometricAnalyzer.ToMetadata(features);
        Assert.Equal(6, metadata["points"]);
        Assert.Equal(10, metadata.Count);
        Assert.Throws<ArgumentNullException>(() => GraphometricAnalyzer.Features(null!));
        Assert.Throws<ArgumentNullException>(() => GraphometricAnalyzer.ToMetadata(null!));
    }

    /// <summary>The JSON columns survive a round trip and a broken value reads as nothing.</summary>
    [Fact]
    public void Json_RoundTripsAndToleratesGarbage()
    {
        var metadata = SignatureJson.ReadMetadata(SignatureJson.Write(new SignatureEnvelopeMetadata { ReminderDays = [3, 1], Amount = 5m, Currency = "CHF", Sandbox = true }));
        Assert.Equal([3, 1], metadata.ReminderDays);
        Assert.True(metadata.Sandbox);
        Assert.Equal(5m, metadata.Amount);
        Assert.False(SignatureJson.ReadMetadata(null).Sandbox);
        Assert.False(SignatureJson.ReadMetadata("{broken").Sandbox);
        var box = SignatureJson.ReadBox(SignatureJson.Write(new SignatureBox(2, 0.1, 0.2, 0.3, 0.4)));
        Assert.Equal(2, box!.Page);
        Assert.Equal(0.4, box.Height);
        Assert.Null(SignatureJson.ReadBox(" "));
        Assert.Equal([1, 2], SignatureJson.ReadNumbers(SignatureJson.Write(new List<int> { 1, 2 })));
        Assert.Empty(SignatureJson.ReadNumbers(null));
        var values = SignatureJson.ReadValues(SignatureJson.Write(new Dictionary<string, string> { ["fiscal_code"] = "X" }));
        Assert.Equal("X", values["fiscal_code"]);
        Assert.Empty(SignatureJson.ReadValues("[]"));
    }

    /// <summary>The audit trail chains its entries and notices a change of any of them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuditTrail_ChainsAndDetectsTampering()
    {
        var logs = new InMemoryRepository<SignatureAuditLog>();
        var trail = new SignatureAuditTrail(logs, TimeProvider.System);
        var envelope = Guid.NewGuid();
        var recipient = Guid.NewGuid();

        var first = await trail.RecordAsync(envelope, "envelope_created", SignatureAuditActor.User(Guid.NewGuid(), "10.0.0.1", new string('a', 600)), new Dictionary<string, object?> { ["z"] = 1, ["a"] = new Dictionary<string, object?> { ["y"] = 2, ["b"] = new[] { 3 } } }, CancellationToken.None);
        var second = await trail.RecordAsync(envelope, "recipient_signed", SignatureAuditActor.Recipient(recipient, null, null), recipient, new Dictionary<string, object?>(), "abc", CancellationToken.None);
        var third = await trail.RecordAsync(envelope, "envelope_completed", SignatureAuditActor.System, null, CancellationToken.None);

        Assert.Equal(1, first.Sequence);
        Assert.Equal(SignatureAuditLog.GenesisHash, first.PreviousHash);
        Assert.Equal(first.EntryHash, second.PreviousHash);
        Assert.Equal(second.EntryHash, third.PreviousHash);
        Assert.Equal(500, first.UserAgent!.Length);
        Assert.StartsWith(/*lang=json,strict*/ """{"a":{"b":[3],"y":2},"z":1}""", first.MetadataJson, StringComparison.Ordinal);
        Assert.Null(second.MetadataJson);
        Assert.Equal(first.EntryHash, SignatureAuditTrail.HashOf(first));
        Assert.True(await trail.VerifyChainAsync(envelope, CancellationToken.None));
        Assert.True(await trail.VerifyChainAsync(Guid.NewGuid(), CancellationToken.None));

        second.Event = "tampered";
        Assert.False(await trail.VerifyChainAsync(envelope, CancellationToken.None));
        second.Event = "recipient_signed";
        third.Sequence = 7;
        Assert.False(await trail.VerifyChainAsync(envelope, CancellationToken.None));
        third.Sequence = 3;
        third.PreviousHash = "x";
        Assert.False(await trail.VerifyChainAsync(envelope, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => trail.RecordAsync(envelope, "x", null!, null, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => SignatureAuditTrail.HashOf(null!));
    }

    /// <summary>A new trail continues the chain that was saved before.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuditTrail_ContinuesTheSavedChain()
    {
        var envelope = Guid.NewGuid();
        var saved = new SignatureAuditLog { EnvelopeId = envelope, Sequence = 4, EntryHash = "h4", OccurredAt = DateTime.UtcNow };
        var trail = new SignatureAuditTrail(new InMemoryRepository<SignatureAuditLog>(saved), TimeProvider.System);

        var next = await trail.RecordAsync(envelope, "document_viewed", SignatureAuditActor.System, null, CancellationToken.None);

        Assert.Equal(5, next.Sequence);
        Assert.Equal("h4", next.PreviousHash);
    }

    /// <summary>The recipients follow the rules of the tier, the routing and the document format.</summary>
    [Fact]
    public void RecipientFactory_AppliesTheRules()
    {
        var factory = new SignatureRecipientFactory(Protector());
        var envelope = Guid.NewGuid();
        var box = new SignatureBox(1, 0.1, 0.1, 0.2, 0.1);

        var sequential = factory.Build(
            envelope,
            [Signer("B@Example.test ", order: 2, box: box), Signer("a@example.test"), Signer("cc@example.test", role: "CC_RECIPIENT", box: box) with { Identity = new SignatureIdentityInput("RSSNNA80A01H501U", "756.1", "IT") }],
            "FES",
            "sequential",
            "pades");
        var parallel = factory.Build(envelope, [Signer("a@example.test", order: 5), Signer("b@example.test", order: 9)], "FES", "parallel", "cades");

        Assert.Equal("b@example.test", sequential[0].Email);
        Assert.Equal(2, sequential[0].SigningOrder);
        Assert.NotNull(sequential[0].SignatureBoxJson);
        Assert.Equal(2, sequential[1].SigningOrder);
        Assert.Null(sequential[2].SignatureBoxJson);
        Assert.StartsWith("p:", sequential[2].IdentityMetadataProtected, StringComparison.Ordinal);
        Assert.Null(sequential[1].IdentityMetadataProtected);
        Assert.All(sequential, r => Assert.Equal("waiting", r.Status));
        Assert.All(parallel, r => Assert.Equal(1, r.SigningOrder));
        Assert.Null(parallel[0].SignatureBoxJson);
        var emptyIdentity = factory.Build(envelope, [Signer("a@example.test") with { Identity = new SignatureIdentityInput(null, string.Empty, null) }], "FES", "sequential", "pades");
        Assert.Null(emptyIdentity[0].IdentityMetadataProtected);
        Assert.Throws<ArgumentNullException>(() => factory.Build(envelope, null!, "FES", "sequential", "pades"));
    }

    /// <summary>The recipients that break a rule are refused with the code of the rule.</summary>
    [Fact]
    public void RecipientFactory_RefusesBrokenRules()
    {
        var factory = new SignatureRecipientFactory(Protector());
        var id = Guid.NewGuid();
        string Code(IReadOnlyList<SignatureRecipientInput> inputs, string level = "FES") =>
            Assert.Throws<FieldRuleViolationException>(() => factory.Build(id, inputs, level, "sequential", "pades")).Code;

        Assert.Equal("signature_duplicate_recipient", Code([Signer("a@example.test"), Signer("A@example.test")]));
        Assert.Equal("signature_strong_authentication_required", Code([Signer("a@example.test")], "FEA"));
        Assert.Equal("signature_phone_required", Code([Signer("a@example.test", auth: "sms_otp")], "FEA"));
        Assert.Equal("signature_auth_method_not_supported", Code([Signer("a@example.test", auth: "spid_cie", phone: "+41791234567")], "FEA"));
        Assert.Equal("signature_no_signer", Code([Signer("a@example.test", role: "CC_RECIPIENT")]));
        Assert.Equal("signature_too_many_recipients", Code([.. Enumerable.Range(0, 21).Select(i => Signer("a" + i.ToString(CultureInfo.InvariantCulture) + "@example.test"))]));
        Assert.Single(factory.Build(id, [Signer("a@example.test", auth: "sms_otp", phone: "+41791234567")], "FEA", "sequential", "pades"));
        Assert.Single(factory.Build(id, [Signer("a@example.test", auth: "graphometric_tablet")], "FEA", "sequential", "pades"));
    }

    /// <summary>The kinds of document are served by the source that registered for them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DocumentRegistry_FindsTheSourceOfAKind()
    {
        var document = new SignableDocument(new byte[] { 1 }, "Order", 10m, "EUR", "pades", "order.pdf");
        var known = Guid.NewGuid();
        var source = new Mock<ISignableDocumentSource>();
        _ = source.SetupGet(s => s.Type).Returns("purchase_order");
        _ = source.Setup(s => s.FindAsync(known, "en", It.IsAny<CancellationToken>())).ReturnsAsync(document);
        _ = source.Setup(s => s.FindAsync(It.Is<Guid>(g => g != known), "en", It.IsAny<CancellationToken>())).ReturnsAsync((SignableDocument?)null);
        var registry = new SignableDocumentRegistry([source.Object]);

        Assert.Same(document, await registry.FindAsync("purchase_order", known, "en", CancellationToken.None));
        Assert.Equal("signature_document_not_found", (await Assert.ThrowsAsync<EntityNotFoundException>(() => registry.FindAsync("purchase_order", Guid.NewGuid(), "en", CancellationToken.None))).Code);
        Assert.Equal("signature_source_unavailable", (await Assert.ThrowsAsync<FieldRuleViolationException>(() => registry.FindAsync("quote", known, "en", CancellationToken.None))).Code);
    }

    /// <summary>The sealed biometric evidence opens only for the document and the signer it was sealed for.</summary>
    [Fact]
    public void BiometricVault_BindsTheEvidence()
    {
        var vault = new SignatureBiometricVault(Protector());
        var recipient = Guid.NewGuid();
        var canvas = new GraphometricCanvas(400, 100);
        GraphometricPoint[] strokes = [new(1, 2, 0.5, 3, 0, null, null)];

        var blob = vault.Seal(recipient, "hash", DateTime.UtcNow, canvas, new GraphometricDevice("Pad", true), strokes);

        Assert.StartsWith("p:", blob, StringComparison.Ordinal);
        Assert.Single(vault.Open(blob, recipient, "hash"));
        Assert.Throws<InvalidOperationException>(() => vault.Open(blob, Guid.NewGuid(), "hash"));
        Assert.Throws<InvalidOperationException>(() => vault.Open(blob, recipient, "other"));
        Assert.Throws<InvalidOperationException>(() => vault.Open("p:null", recipient, "hash"));
        Assert.Throws<ArgumentNullException>(() => vault.Open(null!, recipient, "hash"));
    }

    /// <summary>The mapping profile is valid and maps the envelope, its recipients and the trail.</summary>
    [Fact]
    public void MappingProfile_MapsTheEnvelope()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<SignatureMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();
        var recipient = new SignatureRecipient { FullName = "Anna", SignatureBoxJson = SignatureJson.Write(new SignatureBox(1, 0.1, 0.2, 0.3, 0.4)) };
        var envelope = new SignatureEnvelope { Title = "T", SignedPath = "p", MetadataJson = SignatureJson.Write(new SignatureEnvelopeMetadata { Sandbox = true }) };
        var entry = new SignatureAuditLog { MetadataJson = /*lang=json,strict*/ """{"a":1}""", TimestampToken = "t", Event = "e" };

        Assert.Equal(1, mapper.Map<SignatureRecipientDto>(recipient).SignatureBox!.Page);
        Assert.Null(mapper.Map<SignatureRecipientDto>(new SignatureRecipient()).SignatureBox);
        var dto = mapper.Map<SignatureEnvelopeDto>(envelope);
        Assert.True(dto.HasSignedDocument);
        Assert.True(dto.Sandbox);
        Assert.Empty(dto.Recipients);
        Assert.False(mapper.Map<SignatureEnvelopeDto>(new SignatureEnvelope()).HasSignedDocument);
        var mapped = mapper.Map<SignatureAuditEntryDto>(entry);
        Assert.True(mapped.HasTimestampToken);
        Assert.Equal(1, mapped.Metadata!.Value.GetProperty("a").GetInt32());
        Assert.Null(mapper.Map<SignatureAuditEntryDto>(new SignatureAuditLog()).Metadata);
    }

    /// <summary>Every business error carries its code.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("signature_link_invalid", SignatureErrors.LinkInvalid().Code);
        Assert.Equal("signature_envelope_not_found", SignatureErrors.EnvelopeNotFound().Code);
        Assert.Equal("signature_recipient_not_found", SignatureErrors.RecipientNotFound().Code);
        Assert.Equal("signature_envelope_expired", SignatureErrors.EnvelopeExpired().Code);
        Assert.Equal("signature_envelope_closed", SignatureErrors.LinkClosed().Code);
        Assert.Equal("signature_already_signed", SignatureErrors.AlreadySigned().Code);
        Assert.Equal("signature_not_your_turn", SignatureErrors.NotYourTurn().Code);
        Assert.Equal("signature_envelope_not_draft", SignatureErrors.EnvelopeNotDraft().Code);
        Assert.Equal("signature_envelope_closed", SignatureErrors.EnvelopeClosed().Code);
        Assert.Equal("signature_nothing_to_remind", SignatureErrors.NothingToRemind().Code);
        Assert.Equal("signature_envelope_already_open", SignatureErrors.EnvelopeAlreadyOpen().Code);
        Assert.Equal("file", SignatureErrors.FileRequired().Field);
        Assert.Equal("quote", SignatureErrors.SourceUnavailable("quote").Parameters["type"]);
        Assert.Equal("FEA", SignatureErrors.LevelBelowPolicy("FEA").Parameters["required"]);
        Assert.Equal("FEQ", SignatureErrors.LevelNotSupported("FEQ").Parameters["level"]);
        Assert.Equal("provider_config_id", SignatureErrors.ProviderNotFound().Field);
        Assert.Equal("template_id", SignatureErrors.TemplateNotFound().Field);
        Assert.Equal("file", SignatureErrors.DocumentTooLarge().Field);
        Assert.Equal("expires_at", SignatureErrors.ExpiryInPast().Field);
        Assert.Equal("consent_terms", SignatureErrors.ConsentRequired().Field);
        Assert.Equal("identity", SignatureErrors.IdentityDocumentRequired().Field);
        Assert.Equal("otp", SignatureErrors.OtpExpired().Field);
        Assert.Equal("otp", SignatureErrors.OtpInvalid().Field);
        Assert.Equal(600, SignatureErrors.OtpLocked().RetryAfterSeconds);
        Assert.Equal("reason", SignatureErrors.DeclineReasonRequired().Field);
        Assert.Equal("signature_graphometric_not_required", SignatureErrors.GraphometricNotRequired().Code);
        Assert.Equal("strokes", SignatureErrors.GraphometricTooShort().Field);
    }

    /// <summary>A complete request for an upload is valid and every broken field is named.</summary>
    [Fact]
    public void CreateValidator_NamesEveryBrokenField()
    {
        var validator = new CreateSignatureEnvelopeCommandValidator(TimeProvider.System);
        Assert.True(validator.Validate(Command()).IsValid);
        Assert.Throws<ArgumentNullException>(() => new CreateSignatureEnvelopeCommandValidator(null!));

        var bad = Command(type: "bogus", file: null, recipients: [], level: "X", jurisdiction: null) with
        {
            SignableId = null,
            Amount = -1m,
            Currency = "EU",
            Title = new string('t', 201),
            Subject = new string('s', 201),
            Message = new string('m', 2001),
            RoutingMode = "zigzag",
            ExpirationDays = 91,
            ExpiresAt = DateTime.UtcNow.AddDays(-1),
            ReminderDays = [0, 61, 1, 2, 3, 4],
            Locale = "xx",
        };
        var keys = validator.Validate(bad).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var key in new[] { "signable_type", "signable_id", "amount", "currency", "title", "subject", "message", "required_level", "jurisdiction", "routing_mode", "expiration_days", "expires_at", "reminder_days", "reminder_days.0", "reminder_days.1", "locale", "recipients" })
        {
            Assert.Contains(key, keys);
        }

        var upload = validator.Validate(Command(file: new SignatureUpload("a.pdf", new byte[(15360 * 1024) + 1])) with { Amount = 1_000_000_000_000m }).Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("file", upload);
        Assert.Contains("amount", upload);
        var missingFile = Command() with { File = null };
        Assert.Contains("file", validator.Validate(missingFile).Errors.Select(e => e.PropertyName));
        var missing = new CreateSignatureEnvelopeCommand(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, false, null, null, null);
        var missingKeys = validator.Validate(missing).Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("required_level", missingKeys);
        Assert.Contains("recipients", missingKeys);
    }

    /// <summary>The recipients of a request are checked one by one, with the path of the field.</summary>
    [Fact]
    public void CreateValidator_ChecksEveryRecipient()
    {
        var validator = new CreateSignatureEnvelopeCommandValidator(TimeProvider.System);
        var recipients = new List<SignatureRecipientInput>
        {
            new(null, null, "123", "BOSS", 0, "carrier-pigeon", new SignatureIdentityInput(new string('f', 33), new string('a', 33), "ITA"), new SignatureBox(0, 2d, -1d, 0.01, 0.01)),
            new(new string('n', 161), "not-an-email", "+41791234567", null, 51, null, null, new SignatureBox(null, null, null, null, null)),
            new("Anna", new string('e', 191), null, null, null, null, null, null),
        };
        var failures = validator.Validate(Command(recipients: recipients)).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);

        foreach (var key in new[]
        {
            "recipients.0.full_name", "recipients.0.email", "recipients.0.phone", "recipients.0.role", "recipients.0.signing_order", "recipients.0.auth_method",
            "recipients.0.identity_metadata.fiscal_code", "recipients.0.identity_metadata.ahv_number", "recipients.0.identity_metadata.country",
            "recipients.0.signature_box.page", "recipients.0.signature_box.x", "recipients.0.signature_box.y", "recipients.0.signature_box.width", "recipients.0.signature_box.height",
            "recipients.1.full_name", "recipients.1.email", "recipients.1.signing_order", "recipients.1.signature_box.page", "recipients.1.signature_box.x", "recipients.2.email",
        })
        {
            Assert.Contains(key, failures);
        }

        Assert.DoesNotContain("recipients.1.phone", failures);
        Assert.Contains("recipients", validator.Validate(Command(recipients: [.. Enumerable.Range(0, 21).Select(i => Signer("a" + i.ToString(CultureInfo.InvariantCulture) + "@example.test"))])).Errors.Select(e => e.PropertyName));
    }

    /// <summary>The signature of a recipient needs the consents, a known method and its data.</summary>
    [Fact]
    public void SignValidator_ChecksTheSignature()
    {
        var validator = new SignPublicSigningCommandValidator();
        var ok = new SignPublicSigningCommand("t", true, true, "click", null, null, null, null, null);
        Assert.True(validator.Validate(ok).IsValid);
        Assert.True(validator.Validate(ok with { SignatureMethod = "typed", SignatureData = "Anna", Identity = new Dictionary<string, string?> { ["id_document_type"] = "passport", ["id_document_number"] = "X1", ["fiscal_code"] = null } }).IsValid);

        var bad = new SignPublicSigningCommand("t", false, null, "scribble", null, new string('1', 13), null, null, null);
        var keys = validator.Validate(bad).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        Assert.Contains("consent_terms", keys);
        Assert.Contains("consent_legal", keys);
        Assert.Contains("signature_method", keys);
        Assert.Contains("otp", keys);
        Assert.Contains("signature_data", validator.Validate(ok with { SignatureMethod = "drawn" }).Errors.Select(e => e.PropertyName));
        Assert.Contains("signature_data", validator.Validate(ok with { SignatureMethod = "drawn", SignatureData = new string('x', 400_001) }).Errors.Select(e => e.PropertyName));
        var identity = validator.Validate(ok with
        {
            Identity = new Dictionary<string, string?>
            {
                ["id_document_type"] = "library_card",
                ["id_document_number"] = new string('1', 41),
                ["fiscal_code"] = new string('1', 33),
                ["ahv_number"] = new string('1', 33),
            },
        }).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var key in new[] { "identity.id_document_type", "identity.id_document_number", "identity.fiscal_code", "identity.ahv_number" })
        {
            Assert.Contains(key, identity);
        }
    }

    /// <summary>A refusal needs a reason of three to a thousand characters.</summary>
    [Fact]
    public void DeclineValidator_ChecksTheReason()
    {
        var validator = new DeclinePublicSigningCommandValidator();
        Assert.True(validator.Validate(new DeclinePublicSigningCommand("t", "no thanks", null, null)).IsValid);
        Assert.False(validator.Validate(new DeclinePublicSigningCommand("t", null, null, null)).IsValid);
        Assert.False(validator.Validate(new DeclinePublicSigningCommand("t", "no", null, null)).IsValid);
        Assert.False(validator.Validate(new DeclinePublicSigningCommand("t", new string('x', 1001), null, null)).IsValid);
    }

    /// <summary>A verification needs one of its three inputs, a well-formed hash and a file within the limit.</summary>
    [Fact]
    public void VerifyValidator_ChecksTheInputs()
    {
        var validator = new VerifySignatureQueryValidator();
        Assert.True(validator.Validate(new VerifySignatureQuery("ABCDE-ABCDE-ABCDE-ABCDE", null, null)).IsValid);
        Assert.True(validator.Validate(new VerifySignatureQuery(null, new string('a', 64), null)).IsValid);
        Assert.True(validator.Validate(new VerifySignatureQuery(null, null, new byte[] { 1 })).IsValid);
        Assert.Equal(3, validator.Validate(new VerifySignatureQuery(null, null, null)).Errors.Count);
        Assert.Contains("code", validator.Validate(new VerifySignatureQuery(new string('x', 41), null, null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("sha256", validator.Validate(new VerifySignatureQuery(null, new string('z', 64), null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("sha256", validator.Validate(new VerifySignatureQuery(null, "abc", null)).Errors.Select(e => e.PropertyName));
        Assert.Contains("file", validator.Validate(new VerifySignatureQuery(null, null, new byte[(25600 * 1024) + 1])).Errors.Select(e => e.PropertyName));
    }

    /// <summary>A graphometric capture needs enough samples within the ranges, a canvas, a picture of the right form and the consents.</summary>
    [Fact]
    public void GraphometricValidator_ChecksTheCapture()
    {
        var validator = new RecordGraphometricSignatureCommandValidator();
        var points = Enumerable.Range(0, 8).Select(i => new GraphometricPoint(i, i, 0.5, i * 30, 0, null, null)).ToList();
        var ok = new RecordGraphometricSignatureCommand(Guid.NewGuid(), Guid.NewGuid(), points, new GraphometricCanvas(400, 100), new GraphometricDevice("Pad", true), "data:image/png;base64,AAAA", true, true, null, null, null);
        Assert.True(validator.Validate(ok).IsValid);

        var bad = ok with
        {
            Strokes = [new GraphometricPoint(null, 20000, 2, 700000, 501, 91, -91)],
            Canvas = new GraphometricCanvas(1, null),
            Device = new GraphometricDevice(new string('d', 121), null),
            Image = "data:image/jpeg;base64,AAAA",
            ConsentTerms = null,
            ConsentLegal = false,
            Identity = new Dictionary<string, string?> { ["id_document_type"] = new string('t', 41), ["id_document_number"] = new string('n', 61), ["fiscal_code"] = new string('f', 33) },
        };
        var keys = validator.Validate(bad).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var key in new[]
        {
            "strokes", "strokes.0.x", "strokes.0.y", "strokes.0.pressure", "strokes.0.t", "strokes.0.stroke", "strokes.0.tilt_x", "strokes.0.tilt_y",
            "canvas.width", "canvas.height", "device.name", "image", "consent_terms", "consent_legal", "identity.id_document_type", "identity.id_document_number", "identity.fiscal_code",
        })
        {
            Assert.Contains(key, keys);
        }

        Assert.Contains("strokes", validator.Validate(ok with { Strokes = null }).Errors.Select(e => e.PropertyName));
        Assert.Contains("canvas", validator.Validate(ok with { Canvas = null }).Errors.Select(e => e.PropertyName));
        Assert.Contains("strokes", validator.Validate(ok with { Strokes = [.. Enumerable.Repeat(new GraphometricPoint(0, 0, 0, 0, null, null, null), 20001)] }).Errors.Select(e => e.PropertyName));
    }

    private static ISecretProtector Protector()
    {
        var mock = new Mock<ISecretProtector>();
        _ = mock.Setup(p => p.Protect(It.IsAny<string>())).Returns<string>(text => "p:" + text);
        _ = mock.Setup(p => p.Unprotect(It.IsAny<string>())).Returns<string>(text => text[2..]);
        return mock.Object;
    }

    private static SignatureRecipientInput Signer(string email, string? auth = null, string? phone = null, string? role = null, int? order = null, SignatureBox? box = null) =>
        new("Anna Rossi", email, phone, role, order, auth, Identity: null, box);

    private static CreateSignatureEnvelopeCommand Command(
        string? type = "upload",
        SignatureUpload? file = null,
        IReadOnlyList<SignatureRecipientInput>? recipients = null,
        string? level = "FES",
        string? jurisdiction = "eIDAS") =>
        new(
            type,
            string.Equals(type, "upload", StringComparison.Ordinal) ? null : Guid.NewGuid(),
            file ?? (string.Equals(type, "upload", StringComparison.Ordinal) ? new SignatureUpload("a.pdf", Encoding.ASCII.GetBytes("%PDF-1.4")) : null),
            Amount: null,
            Currency: null,
            Title: "Lease",
            Subject: null,
            Message: null,
            level,
            jurisdiction,
            RoutingMode: null,
            ProviderConfigId: null,
            TemplateId: null,
            ExpirationDays: null,
            ExpiresAt: null,
            ReminderDays: null,
            Locale: null,
            Send: false,
            recipients ?? [Signer("anna@example.test")],
            Ip: null,
            UserAgent: null);
}
