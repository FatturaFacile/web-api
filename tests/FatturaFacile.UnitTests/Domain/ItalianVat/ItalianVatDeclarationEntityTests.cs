// <copyright file="ItalianVatDeclarationEntityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.UnitTests.Domain.ItalianVat;

public sealed class ItalianVatDeclarationEntityTests
{
    private static readonly DateTime At = new(2026, 4, 10, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Communication_StartsAsAnUnsignedDraft()
    {
        var communication = new ItalianVatLipeCommunication(2025, 2);
        var tenant = Guid.CreateVersion7();
        communication.AssignTenant(tenant);

        Assert.Equal((2025, 2, tenant), (communication.Year, communication.Quarter, communication.TenantId));
        Assert.Equal(("draft", "unsigned", "unbalanced"), (communication.Status, communication.SignatureStatus, communication.ReconciliationStatus));
        Assert.Equal(("[]", "{}", "[]"), (communication.SettlementIdsJson, communication.TotalsJson, communication.XsdErrorsJson));
    }

    [Fact]
    public void Communication_FollowsTheSignatureAndTransmissionStates()
    {
        var communication = Built();
        communication.Reconcile("balanced", "{}");
        communication.Sign("digest", "fingerprint", At);
        Assert.Equal(("signed", "signed", "digest", "fingerprint", At), (communication.Status, communication.SignatureStatus, communication.SignatureDigest, communication.SignerFingerprint, communication.SignedAt));

        communication.MarkReady();
        communication.MarkTransmitted("12345678901234567", At);
        Assert.Equal(("transmitted", "12345678901234567", At, "balanced", "{}"), (communication.Status, communication.TransmissionProtocol, communication.TransmittedAt, communication.ReconciliationStatus, communication.ReconciliationJson));
        _ = Assert.Throws<InvalidOperationException>(() => communication.Rebuild(Content()));

        communication.MarkRejected("Wrong period");
        Assert.Equal(("rejected", "Wrong period"), (communication.Status, communication.RejectionReason));
    }

    [Fact]
    public void Communication_Rebuild_DiscardsSignatureAndTransmission()
    {
        var communication = Built();
        communication.Sign("digest", "fingerprint", At);
        communication.MarkTransmitted("12345678901234567", At);
        communication.MarkRejected("Wrong");

        communication.Rebuild(Content());

        Assert.Equal(("validated", "unsigned"), (communication.Status, communication.SignatureStatus));
        Assert.Null(communication.SignatureDigest);
        Assert.Null(communication.SignerFingerprint);
        Assert.Null(communication.SignedAt);
        Assert.Null(communication.TransmissionProtocol);
        Assert.Null(communication.TransmittedAt);
        Assert.Null(communication.RejectionReason);
        Assert.Equal(("file.xml", "<x/>", "[1]", "{1}", "[2]"), (communication.FileName, communication.XmlContent, communication.SettlementIdsJson, communication.TotalsJson, communication.XsdErrorsJson));
        _ = Assert.Throws<ArgumentNullException>(() => communication.Rebuild(null!));
    }

    [Fact]
    public void Communication_RejectSignature_ReturnsToValidated()
    {
        var communication = Built();
        communication.Sign("digest", "fingerprint", At);

        communication.RejectSignature();

        Assert.Equal(("validated", "invalid"), (communication.Status, communication.SignatureStatus));
        Assert.Null(communication.SignatureDigest);
        Assert.Null(communication.SignedAt);
    }

    [Fact]
    public void Reconciliation_AppliesFiguresAndClosesOnlyWhenReconciled()
    {
        var reconciliation = new ItalianVatAnnualReconciliation(2025);
        var by = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();
        reconciliation.AssignTenant(tenant);
        Assert.Equal((2025, "draft", 100, false), (reconciliation.Year, reconciliation.Status, reconciliation.ProRataPercentage, reconciliation.IsFinalized));
        _ = Assert.Throws<InvalidOperationException>(() => reconciliation.Close(At, by));
        _ = Assert.Throws<ArgumentNullException>(() => reconciliation.Apply(null!));

        var figures = new ItalianVatAnnualFigures
        {
            PeriodsJson = "[0]",
            TotalOutputVat = 1m,
            TotalInputVat = 2m,
            ProRataPercentage = 3,
            ProRataAdjustment = 4m,
            PriorYearCredit = 5m,
            InterestTotal = 6m,
            PaidTotal = 7m,
            AnnualDebit = 8m,
            AnnualCredit = 9m,
            LedgerBalance = 10m,
            Difference = 11m,
            IsReconciled = true,
            DiagnosticsJson = "[1]",
        };
        reconciliation.Apply(figures);
        reconciliation.Close(At, by);

        Assert.Equal(("[0]", "[1]", 1m, 2m, 3, 4m, 5m), (reconciliation.PeriodsJson, reconciliation.DiagnosticsJson, reconciliation.TotalOutputVat, reconciliation.TotalInputVat, reconciliation.ProRataPercentage, reconciliation.ProRataAdjustment, reconciliation.PriorYearCredit));
        Assert.Equal((6m, 7m, 8m, 9m, 10m, 11m), (reconciliation.InterestTotal, reconciliation.PaidTotal, reconciliation.AnnualDebit, reconciliation.AnnualCredit, reconciliation.LedgerBalance, reconciliation.Difference));
        Assert.Equal(("finalized", true, At, by, tenant), (reconciliation.Status, reconciliation.IsFinalized, reconciliation.FinalizedAt, reconciliation.FinalizedBy, reconciliation.TenantId));
        _ = Assert.Throws<InvalidOperationException>(() => reconciliation.Apply(figures));
    }

    [Theory]
    [InlineData("12345678903", true)]
    [InlineData("98765432103", true)]
    [InlineData("12345678901", false)]
    [InlineData("00000001008", false)]
    [InlineData("IT123456789", false)]
    [InlineData("1234567890", false)]
    public void VatNumber_NeedsElevenDigitsAndTheCheckDigit(string value, bool expected) =>
        Assert.Equal(expected, ItalianTaxCodes.IsValidVatNumber(value));

    [Theory]
    [InlineData("12345678903", true)]
    [InlineData("RSSMRA80A01H501U", true)]
    [InlineData("RSSMRA80A41H501Y", true)]
    [InlineData("RSSMRA80A01H50MM", true)]
    [InlineData("RSSMRA80A01H501A", false)]
    [InlineData("RSSMRA80A00H501V", false)]
    [InlineData("RSSMRA80B30H501X", false)]
    [InlineData("RSSMRA80A32H501C", false)]
    [InlineData("1234567890123456", false)]
    [InlineData("ABC", false)]
    public void TaxCode_ChecksCompanyAndPersonCodes(string value, bool expected) =>
        Assert.Equal(expected, ItalianTaxCodes.IsValidTaxCode(value));

    private static ItalianVatLipeContent Content() => new("validated", "[1]", "{1}", "file.xml", "<x/>", "[2]");

    private static ItalianVatLipeCommunication Built()
    {
        var communication = new ItalianVatLipeCommunication(2025, 1);
        communication.Rebuild(Content());
        return communication;
    }
}
