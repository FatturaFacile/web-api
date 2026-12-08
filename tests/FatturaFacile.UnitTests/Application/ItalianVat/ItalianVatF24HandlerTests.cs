// <copyright file="ItalianVatF24HandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.F24;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

/// <summary>
/// Tests of the F24 handlers and validator.
/// </summary>
public sealed class ItalianVatF24HandlerTests
{
    private readonly ItalianTaxHarness _harness = new();

    [Fact]
    public async Task Sync_Pay_AndReconcile()
    {
        var settlement = new WithholdingSettlement(2025, 3, "EUR");
        _harness.Settlements.Items.Add(settlement);
        _harness.AddLine(Guid.CreateVersion7(), Guid.CreateVersion7(), "RT01", 200m, settlement.Id, code: null);
        _harness.AddLine(Guid.CreateVersion7(), Guid.CreateVersion7(), "RT03", 40m, settlement.Id, "1713");
        var sync = new SyncItalianVatF24CommandHandler(_harness.Settlements, _harness.Lines, _harness.Payments, _harness.F24Reader, _harness.UnitOfWork.Object);

        _ = await sync.Handle(new(2025), CancellationToken.None);
        var rows = await sync.Handle(new(2025), CancellationToken.None);

        Assert.Equal(["1040", "1713"], rows.Select(r => r.TaxCode));
        Assert.Equal((200m, 0m, ItalianVatF24Statuses.Due, new DateOnly(2025, 4, 16)), (rows[0].AmountDue, rows[0].AmountPaid, rows[0].Status, rows[0].DueDate));

        var record = new RecordItalianVatF24PaymentCommandHandler(_harness.Payments, _harness.UnitOfWork.Object);
        var paid = await record.Handle(new() { Id = rows[0].Id, Amount = 200m, PaidAt = new DateTime(2025, 4, 10, 0, 0, 0, DateTimeKind.Utc), Reference = "R" }, CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => record.Handle(new() { Id = Guid.CreateVersion7(), Amount = 1m, PaidAt = DateTime.UnixEpoch }, CancellationToken.None));
        Assert.Equal((ItalianVatF24Statuses.Paid, "R", new DateOnly(2025, 4, 10)), (paid.Status, paid.Reference, paid.PaidAt));
        Assert.Equal(ItalianVatCuRefusals.F24NotFound, missing.Code);

        var certification = new ItalianVatCuCertification(2025, Guid.CreateVersion7(), "A");
        certification.Rebuild(
            new ItalianVatCuContent(new ItalianVatCuRecipient("N", null, null, "legal"), "A", new ItalianVatCuFigures(1220m, 0m, 1000m, 200m, 40m, 1)),
            valid: true,
            "[]");
        _harness.Certifications.Items.Add(certification);
        var reconcile = new ReconcileItalianVatF24QueryHandler(_harness.Certifications, _harness.F24Reader);
        var open = await reconcile.Handle(new(2025), CancellationToken.None);
        _ = await record.Handle(new() { Id = rows[1].Id, Amount = 40m, PaidAt = DateTime.UnixEpoch }, CancellationToken.None);
        var closed = await reconcile.Handle(new(2025), CancellationToken.None);
        var listed = await new ListItalianVatF24QueryHandler(_harness.F24Reader).Handle(new(2025), CancellationToken.None);

        Assert.Equal((240m, 240m, 200m, 0m, 40m, "unbalanced"), (open.CertifiedWithheld, open.Due, open.Paid, open.DueDifference, open.Unpaid, open.Status));
        Assert.Equal(("balanced", 2, 2), (closed.Status, closed.ByTaxCode.Count, listed.Count));
    }

    [Fact]
    public void Validator_ChecksTheAmountDateAndReference()
    {
        var validator = new RecordItalianVatF24PaymentCommandValidator();

        var empty = validator.Validate(new RecordItalianVatF24PaymentCommand());
        var invalid = validator.Validate(new RecordItalianVatF24PaymentCommand { Amount = 0m, PaidAt = DateTime.UnixEpoch, Reference = new string('x', 41) });
        var valid = validator.Validate(new RecordItalianVatF24PaymentCommand { Amount = 0.01m, PaidAt = DateTime.UnixEpoch });

        Assert.Equal(["amount", "paid_at"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["amount", "reference"], invalid.Errors.Select(e => e.PropertyName));
        Assert.True(valid.IsValid);
    }
}
