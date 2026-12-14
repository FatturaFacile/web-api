// <copyright file="PaymentBatchEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.UnitTests.Domain.Treasury;

/// <summary>
/// The payment batch entities: the life cycle of a batch and of its payments, the approval, the execution and the CSV profile.
/// </summary>
public sealed class PaymentBatchEntitiesTests
{
    private const string Iban = "IT60X0542811101000000123456";

    [Fact]
    public void Batch_GoesFromDraftToExecuted_AndTellsWhereItIs()
    {
        var batch = NewBatch();

        Assert.Equal(PaymentBatchStatuses.Draft, batch.Status);
        Assert.False(batch.HasBeenExported);
        batch.SetTotals(172.5m, 2);
        batch.SetPreviewHash(new string('a', 64));
        batch.SubmitForApproval();
        Assert.True(batch.IsIn(PaymentBatchStatuses.PendingApproval));
        batch.Approve();
        batch.Export("<xml/>", "MSG-1", new string('b', 64), new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc), Guid.NewGuid());

        Assert.Equal((PaymentBatchStatuses.Exported, "MSG-1", 2, true, true, false), (batch.Status, batch.Pain001MessageId, batch.ItemCount, batch.HasBeenExported, batch.AwaitsOutcome, batch.IsSettled));
        batch.Settle(PaymentBatchStatuses.PartiallyExecuted);
        Assert.True(batch.AwaitsOutcome && batch.IsSettled);
        batch.Settle(PaymentBatchStatuses.Executed);
        Assert.True(!batch.AwaitsOutcome && batch.IsSettled);
        batch.Cancel();
        Assert.Equal(PaymentBatchStatuses.Rejected, batch.Status);
        Assert.Throws<ArgumentNullException>(() => batch.IsIn(null!));
    }

    [Fact]
    public void Batch_RecognisesARibaCollection()
    {
        var riba = new PaymentBatch(Guid.NewGuid(), "RB-1", PaymentBatchMethods.Riba, "cbi", "09", new DateOnly(2026, 3, 10), "EUR", preparedBy: null);

        Assert.True(riba.IsRiba);
        Assert.False(NewBatch().IsRiba);
        Assert.Contains(PaymentBatchMethods.Riba, PaymentBatchMethods.All);
    }

    [Fact]
    public void Line_IsExecutedRejectedOrCancelled()
    {
        var executed = NewLine();
        var rejected = NewLine();
        var cancelled = NewLine();
        executed.SetReferences("supplier", Guid.NewGuid(), "COBADEFFXXX", "Invoice 1", "RF18", Guid.NewGuid());
        executed.Execute();
        rejected.Reject("AC04", "Closed account");
        cancelled.Cancel("Not needed");

        Assert.Equal(("executed", "COBADEFFXXX", "supplier"), (executed.Status, executed.RecipientBic, executed.RecipientType));
        Assert.Equal(("rejected", "AC04", "Closed account"), (rejected.Status, rejected.ErrorCode, rejected.ErrorMessage));
        Assert.Equal(("cancelled", "Not needed"), (cancelled.Status, cancelled.ErrorMessage));
    }

    [Fact]
    public void Approval_AndExecution_RecordTheirFacts()
    {
        var approval = new PaymentApproval(Guid.NewGuid(), Guid.NewGuid(), new string('c', 64), "10.0.0.1", "Approved", new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc));
        var execution = new PaymentExecution(Guid.NewGuid(), "sepa_pain001");
        var cleared = new DateTime(2026, 3, 11, 0, 0, 0, DateTimeKind.Utc);

        execution.RecordOutcome("BANK-1", new string('S', 30), cleared, "{}");

        Assert.Equal("10.0.0.1", approval.IpAddress);
        Assert.Equal(("BANK-1", 20, cleared), (execution.BankTransmissionReference, execution.Pain002StatusCode!.Length, execution.ClearingTimestamp));
        Assert.Throws<ArgumentNullException>(() => execution.RecordOutcome("B", null!, null, "{}"));
    }

    [Fact]
    public void CsvProfile_KeepsTheMapping_AndTheTenant()
    {
        var tenant = Guid.NewGuid();
        var profile = new StatementCsvProfile("Bank", "EUR", ";", true, "d/m/Y", ",", ".", Iban, /*lang=json,strict*/ "{\"amount\":\"A\"}");
        profile.AssignTenant(tenant);

        Assert.Equal(("Bank", ";", /*lang=json,strict*/ "{\"amount\":\"A\"}", tenant), (profile.Name, profile.Delimiter, profile.ColumnsJson, profile.TenantId));
    }

    private static PaymentBatch NewBatch() =>
        new(Guid.NewGuid(), "PAY-1", PaymentBatchMethods.SepaCreditTransfer, "sepa_pain_001_it", "09", new DateOnly(2026, 3, 10), "EUR", Guid.NewGuid());

    private static PaymentLine NewLine() =>
        new(Guid.NewGuid(), 1, "Supplier", Iban, 10m, "EUR", "INSTR-1", "E2E-1", new DateOnly(2026, 3, 10));
}
