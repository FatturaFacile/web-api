// <copyright file="ItalianVatLipeHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.ItalianVat.Lipe;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.ItalianVatDeclarationHarness;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatLipeHandlerTests
{
    private readonly ItalianVatDeclarationHarness _harness = new();

    [Fact]
    public async Task Reconciler_ClassifiesEverySettlement()
    {
        var balanced = _harness.AddPosted(1);
        var different = _harness.AddPosted(2, booked: 100m);
        var carried = _harness.AddPosted(3, Figures() with { PayableAmount = 20m, BelowMinimumPayment = true }, booked: 0m);
        var unposted = Calculated(4);

        var result = await _harness.Reconciler.ReconcileAsync([balanced, different, carried, unposted], CancellationToken.None);

        Assert.Equal(["balanced", "difference", "carried_forward", "missing_entry"], result.Rows.Select(r => r.Status));
        Assert.Equal(("110.00", "100.00", "10.00", "2025-02-01/2025-02-28"), (result.Rows[1].Expected, result.Rows[1].Ledger, result.Rows[1].Difference, result.Rows[1].Period));
        Assert.Null(result.Rows[3].Ledger);
        Assert.Null(result.Rows[3].Difference);
        Assert.Equal(("unbalanced", "350.00", "210.00", "140.00"), (result.Status, result.TotalExpected, result.TotalLedger, result.TotalDifference));
    }

    [Fact]
    public async Task Reconciler_UsesTheConfiguredAccountAndNeedsOne()
    {
        var settlement = _harness.AddPosted(1);
        var empty = await _harness.Reconciler.ReconcileAsync([], CancellationToken.None);
        _harness.Accounts.Items.Clear();
        var without = await _harness.Reconciler.ReconcileAsync([settlement], CancellationToken.None);
        var setting = new VatTaxSetting();
        setting.Apply(setting.ToValues() with { SettlementAccountId = _harness.Erario.Id });
        _harness.Settings.Items.Add(setting);
        var configured = await _harness.Reconciler.ReconcileAsync([settlement], CancellationToken.None);

        Assert.Equal("unbalanced", empty.Status);
        Assert.Equal("missing_entry", Assert.Single(without.Rows).Status);
        Assert.Equal("balanced", configured.Status);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Reconciler.ReconcileAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Generate_BuildsValidatesAndReconcilesTheQuarter()
    {
        _harness.AddFirstQuarter();
        var ignored = Calculated(1, periodType: "quarterly");
        _harness.Settlements.Items.Add(ignored);

        var created = await _harness.Generate.Handle(Quarter(1), CancellationToken.None);

        Assert.Equal(("validated", "balanced", "unsigned", "IT12345678903_LI_00001.xml"), (created.Status, created.ReconciliationStatus, created.SignatureStatus, created.FileName));
        Assert.Empty(created.XsdErrors);
        Assert.Equal(3, created.SettlementIds.Count);
        Assert.DoesNotContain(ignored.Id, created.SettlementIds);
        Assert.Equal("330.00", created.Totals.Balance);
        _ = Assert.Single(_harness.Communications.Added);
    }

    [Fact]
    public async Task Generate_RebuildsTheExistingCommunicationAndKeepsADraftWithErrors()
    {
        _harness.AddFirstQuarter();
        var first = await _harness.Generate.Handle(Quarter(1), CancellationToken.None);
        _harness.Tenant.SetFiscalIdentifiers(null, "12345678901", null);

        var second = await _harness.Generate.Handle(Quarter(1), CancellationToken.None);

        Assert.Equal((first.Id, "draft"), (second.Id, second.Status));
        Assert.Contains("The company tax code is not valid.", second.XsdErrors);
        _ = Assert.Single(_harness.Communications.Items);
    }

    [Fact]
    public async Task Generate_RefusesATransmittedQuarterAndAMissingCompany()
    {
        _harness.AddFirstQuarter();
        var created = await _harness.Generate.Handle(Quarter(1), CancellationToken.None);
        _harness.Communications.Items.Single().MarkTransmitted("12345678901234567", Now);

        var locked = await Assert.ThrowsAsync<ConflictException>(() => _harness.Generate.Handle(Quarter(1), CancellationToken.None));
        _harness.Communications.Items.Clear();
        _harness.TenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);
        var missing = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Generate.Handle(Quarter(1), CancellationToken.None));

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal(("italian_vat_lipe_already_transmitted", "italian_vat_lipe_vat_number_missing"), (locked.Code, missing.Code));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Generate.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Queries_ListNewestFirstGetAndDownload()
    {
        var older = Stored(2024, 4);
        var newer = Stored(2025, 1);
        var latest = Stored(2025, 2);
        var list = new ListItalianVatLipeQueryHandler(_harness.Communications);

        var all = await list.Handle(new ListItalianVatLipeQuery(), CancellationToken.None);
        var filtered = await list.Handle(new ListItalianVatLipeQuery(2025), CancellationToken.None);
        var shown = await new GetItalianVatLipeQueryHandler(_harness.Store).Handle(new GetItalianVatLipeQuery(older.Id), CancellationToken.None);
        var file = await new DownloadItalianVatLipeXmlQueryHandler(_harness.Store).Handle(new DownloadItalianVatLipeXmlQuery(older.Id), CancellationToken.None);

        Assert.Equal([latest.Id, newer.Id, older.Id], all.Select(c => c.Id));
        Assert.Equal([latest.Id, newer.Id], filtered.Select(c => c.Id));
        Assert.Equal((older.Id, 2024, 4), (shown.Id, shown.Year, shown.Quarter));
        Assert.Equal(("file.xml", "application/xml", "<x/>"), (file.FileName, file.ContentType, Encoding.UTF8.GetString(file.Content.Span)));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Store.FindAsync(Guid.CreateVersion7(), CancellationToken.None));
        Assert.Equal("italian_vat_lipe_not_found", missing.Code);
    }

    [Fact]
    public async Task Reconcile_RereadsTheLedger()
    {
        _harness.AddFirstQuarter();
        var created = await _harness.Generate.Handle(Quarter(1), CancellationToken.None);
        _harness.Lines.Items.Clear();

        var refreshed = await new ReconcileItalianVatLipeCommandHandler(_harness.Store).Handle(new ReconcileItalianVatLipeCommand(created.Id), CancellationToken.None);

        Assert.Equal(("unbalanced", "0.00"), (refreshed.ReconciliationStatus, refreshed.Reconciliation!.TotalLedger));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Store.RefreshAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Signature_IsRecordedWithTheDigestOfTheExactFile()
    {
        var stored = Stored(2025, 1);

        var signed = await Sign(stored.Id);

        Assert.Equal(("signed", "signed", "print-of-CERT"), (signed.Status, signed.SignatureStatus, signed.SignerFingerprint));
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData("<x/>"u8)), signed.SignatureDigest);
        Assert.Equal("<x/>", _harness.Verifier.Content);
        Assert.Equal("2026-04-10T08:00:00+00:00", signed.SignedAt);
    }

    [Fact]
    public async Task Signature_ThatDoesNotVerifyIsRecordedBeforeRefusing()
    {
        var stored = Stored(2025, 1);
        _harness.Verifier.Accepts = false;

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Sign(stored.Id));

        Assert.Equal("italian_vat_lipe_signature_invalid", refusal.Code);
        Assert.Equal(("validated", "invalid"), (stored.Status, stored.SignatureStatus));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Signature_NeedsASignableStatus()
    {
        var draft = Stored(2025, 1, status: "draft");

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Sign(draft.Id));

        Assert.Equal(("italian_vat_lipe_not_signable", "draft"), (refusal.Code, refusal.Parameters!["status"]));
    }

    [Fact]
    public async Task Ready_ListsEveryProblem()
    {
        var draft = Stored(2025, 1, errors: "[\"broken\"]");
        var handler = new MarkItalianVatLipeReadyCommandHandler(_harness.Store);

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new MarkItalianVatLipeReadyCommand(draft.Id), CancellationToken.None));
        draft.Sign("another-content", null, Now);
        var stale = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new MarkItalianVatLipeReadyCommand(draft.Id), CancellationToken.None));

        Assert.Equal("schema,signature,reconciliation", refusal.Parameters!["problems"]);
        Assert.Equal("schema,signature,reconciliation", stale.Parameters!["problems"]);
    }

    [Fact]
    public async Task ReadyThenTransmissionThenRejection_FollowTheStates()
    {
        _harness.AddFirstQuarter();
        var created = await _harness.Generate.Handle(Quarter(1), CancellationToken.None);
        _ = await Sign(created.Id);
        var transmit = new RecordItalianVatLipeTransmissionCommandHandler(_harness.Store, _harness.Clock.Object);
        var reject = new RecordItalianVatLipeRejectionCommandHandler(_harness.Store);
        var transmission = new RecordItalianVatLipeTransmissionCommand { Id = created.Id, Protocol = "12345678901234567" };
        var rejection = new RecordItalianVatLipeRejectionCommand { Id = created.Id, Reason = "Wrong" };

        var early = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => transmit.Handle(transmission, CancellationToken.None));
        var premature = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => reject.Handle(rejection, CancellationToken.None));
        var ready = await new MarkItalianVatLipeReadyCommandHandler(_harness.Store).Handle(new MarkItalianVatLipeReadyCommand(created.Id), CancellationToken.None);
        var transmitted = await transmit.Handle(transmission, CancellationToken.None);
        var rejected = await reject.Handle(rejection, CancellationToken.None);

        Assert.Equal(("status", "status"), (early.Parameters!["problems"], premature.Parameters!["problems"]));
        Assert.Equal("ready", ready.Status);
        Assert.Equal(("transmitted", "2026-04-10T08:00:00+00:00"), (transmitted.Status, transmitted.TransmittedAt));
        Assert.Equal(("rejected", "Wrong"), (rejected.Status, rejected.RejectionReason));
    }

    [Fact]
    public async Task Transmission_KeepsTheGivenInstant()
    {
        var stored = Stored(2025, 1);
        stored.MarkReady();

        var transmitted = await new RecordItalianVatLipeTransmissionCommandHandler(_harness.Store, _harness.Clock.Object).Handle(
            new RecordItalianVatLipeTransmissionCommand { Id = stored.Id, Protocol = "12345678901234567", TransmittedAt = new DateTime(2025, 5, 20, 8, 0, 0, DateTimeKind.Utc) },
            CancellationToken.None);

        Assert.Equal("2025-05-20T08:00:00+00:00", transmitted.TransmittedAt);
    }

    [Theory]
    [InlineData(null, null, "year", "quarter")]
    [InlineData(2016, 0, "year", "quarter")]
    [InlineData(2101, 5, "year", "quarter")]
    public void GenerateValidator_RefusesMissingAndOutOfRangeValues(int? year, int? quarter, string first, string second)
    {
        var result = new GenerateItalianVatLipeCommandValidator().Validate(new GenerateItalianVatLipeCommand { Year = year, Quarter = quarter });

        Assert.Equal([first, second], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void Validators_AcceptAndRefuse()
    {
        Assert.True(new GenerateItalianVatLipeCommandValidator().Validate(Quarter(4)).IsValid);
        Assert.True(new ListItalianVatLipeQueryValidator().Validate(new ListItalianVatLipeQuery()).IsValid);
        Assert.False(new ListItalianVatLipeQueryValidator().Validate(new ListItalianVatLipeQuery(2000)).IsValid);
        Assert.Equal(["signature", "certificate"], new AttachItalianVatLipeSignatureCommandValidator().Validate(new AttachItalianVatLipeSignatureCommand()).Errors.Select(e => e.PropertyName));
        var rejection = new RecordItalianVatLipeRejectionCommandValidator();
        Assert.False(rejection.Validate(new RecordItalianVatLipeRejectionCommand()).IsValid);
        Assert.False(rejection.Validate(new RecordItalianVatLipeRejectionCommand { Reason = new string('x', 1001) }).IsValid);
        Assert.True(rejection.Validate(new RecordItalianVatLipeRejectionCommand { Reason = new string('x', 1000) }).IsValid);
    }

    [Theory]
    [InlineData("12345678901234567", true)]
    [InlineData("12345678901234567-000001", true)]
    [InlineData("12345678901234567/000001", true)]
    [InlineData("1234567890123456", false)]
    [InlineData("12345678901234567-1", false)]
    [InlineData("12345678901234567\n", false)]
    [InlineData(null, false)]
    public void TransmissionValidator_ChecksTheProtocol(string? protocol, bool valid) =>
        Assert.Equal(valid, new RecordItalianVatLipeTransmissionCommandValidator().Validate(new RecordItalianVatLipeTransmissionCommand { Protocol = protocol }).IsValid);

    [Fact]
    public void Commands_AreTransactionalUnlessTheyKeepDataWhenRefused()
    {
        Assert.True(typeof(ITransactionalRequest).IsAssignableFrom(typeof(GenerateItalianVatLipeCommand)));
        Assert.False(typeof(ITransactionalRequest).IsAssignableFrom(typeof(AttachItalianVatLipeSignatureCommand)));
        Assert.False(typeof(ITransactionalRequest).IsAssignableFrom(typeof(MarkItalianVatLipeReadyCommand)));
    }

    private static GenerateItalianVatLipeCommand Quarter(int number) => new() { Year = 2025, Quarter = number };

    private Task<ItalianVatLipeDto> Sign(Guid id) =>
        new AttachItalianVatLipeSignatureCommandHandler(_harness.Store, _harness.Verifier, _harness.Clock.Object)
            .Handle(new AttachItalianVatLipeSignatureCommand { Id = id, Signature = "c2ln", Certificate = "CERT" }, CancellationToken.None);

    private ItalianVatLipeCommunication Stored(int year, int quarter, string status = "validated", string errors = "[]")
    {
        var communication = new ItalianVatLipeCommunication(year, quarter);
        var totals = FatturaFacile.Application.ItalianVat.ItalianVatJson.Write(ItalianVatLipeCalculator.Totals([]));
        communication.Rebuild(new ItalianVatLipeContent(status, "[]", totals, "file.xml", "<x/>", errors));
        _harness.Communications.Items.Add(communication);
        return communication;
    }
}
