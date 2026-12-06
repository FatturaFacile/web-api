// <copyright file="JournalEntryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class JournalEntryTests
{
    private static readonly DateOnly Day = new(2026, 3, 31);
    private static readonly DateTime Now = new(2026, 4, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void NewEntry_IsADraftWithItsFields()
    {
        var period = Guid.NewGuid();

        var entry = Entry(period);

        Assert.Equal((period, "JE-1", Day, Day, "Sale", "statutory", "standard", JournalStatuses.Draft), (entry.FiscalPeriodId, entry.EntryNumber, entry.PostingDate, entry.DocumentDate, entry.Description, entry.LedgerType, entry.JournalType, entry.Status));
        Assert.True(entry.IsDraft);
        Assert.False(entry.IsPosted);
        Assert.False(entry.IsPendingApproval);
        Assert.Null(entry.JournalNumber);
        Assert.False(entry.FiduciaryVerified);
    }

    [Fact]
    public void NewEntry_RejectsABlankEntryNumber() =>
        Assert.ThrowsAny<ArgumentException>(() => new JournalEntry(Guid.NewGuid(), " ", Day, Day, "Sale", "statutory", "standard"));

    [Fact]
    public void AssignTenantAndCompany_StampTheOwner()
    {
        var entry = Entry();
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        entry.AssignTenant(tenant);
        entry.AssignCompany(company);

        Assert.Equal((tenant, company), (entry.TenantId, entry.CompanyId));
    }

    [Fact]
    public void LinkSource_KeepsTheSourceAndTheLinks()
    {
        var entry = Entry();
        var source = Guid.NewGuid();
        var batch = Guid.NewGuid();
        var recurring = Guid.NewGuid();
        var workflow = Guid.NewGuid();

        entry.LinkSource("invoice", source, "INV-1", batch, recurring, workflow);

        Assert.Equal(("invoice", source, "INV-1", batch, recurring, workflow), (entry.SourceDocumentType, entry.SourceDocumentId, entry.DocumentNumber, entry.BatchId, entry.RecurringJournalId, entry.WorkflowInstanceId));
    }

    [Fact]
    public void ScheduleReversal_SetsAndClearsTheDate()
    {
        var entry = Entry();

        entry.ScheduleReversal(Day.AddDays(1));
        Assert.Equal(Day.AddDays(1), entry.AutoReverseOn);
        entry.ScheduleReversal(null);

        Assert.Null(entry.AutoReverseOn);
    }

    [Fact]
    public void RecordFiduciaryVerification_StoresTheVerification()
    {
        var entry = Entry();
        var fiduciary = Guid.NewGuid();

        entry.RecordFiduciaryVerification(verified: true, Now, fiduciary, "Checked");

        Assert.Equal((true, Now, fiduciary, "Checked"), (entry.FiduciaryVerified, entry.FiduciaryVerifiedAt, entry.FiduciaryVerifiedBy, entry.FiduciaryVerificationNote));
    }

    [Fact]
    public void SetTotal_StoresTheTotal()
    {
        var entry = Entry();

        entry.SetTotal(12.5m);

        Assert.Equal(12.5m, entry.TotalAmount);
    }

    [Theory]
    [InlineData(JournalStatuses.Draft)]
    [InlineData(JournalStatuses.PendingApproval)]
    public void Hold_AcceptsADraftAndAWaitingJournal(string status)
    {
        var entry = Entry();

        entry.Hold(status);

        Assert.Equal(status, entry.Status);
    }

    [Theory]
    [InlineData(JournalStatuses.Posted)]
    [InlineData("other")]
    public void Hold_RejectsAnyOtherStatus(string status) =>
        Assert.Throws<ArgumentException>(() => Entry().Hold(status));

    [Fact]
    public void AssignNumber_NumbersTheEntryOnce()
    {
        var entry = Entry();
        var year = Guid.NewGuid();

        entry.AssignNumber(year, 7);
        entry.AssignNumber(Guid.NewGuid(), 8);

        Assert.Equal((year, 7), (entry.FiscalYearId, entry.JournalNumber));
    }

    [Fact]
    public void Post_MarksTheEntryPosted()
    {
        var entry = Entry();
        var user = Guid.NewGuid();

        entry.Post(Now, user);

        Assert.Equal((JournalStatuses.Posted, Now, user, true), (entry.Status, entry.PostedAt, entry.PostedBy, entry.IsPosted));
    }

    [Fact]
    public void Submit_WaitsForApprovalAndForgetsAnEarlierRejection()
    {
        var entry = Entry();
        var user = Guid.NewGuid();
        entry.Reject(Now, user, "No");

        entry.Submit(Now.AddHours(1), user);

        Assert.Equal((JournalStatuses.PendingApproval, user, Now.AddHours(1), true), (entry.Status, entry.SubmittedBy, entry.SubmittedAt, entry.IsPendingApproval));
        Assert.Null(entry.RejectedAt);
        Assert.Null(entry.RejectedBy);
        Assert.Null(entry.RejectionReason);
    }

    [Fact]
    public void RecordSubmission_KeepsTheSubmitterWithoutChangingTheStatus()
    {
        var entry = Entry();
        var user = Guid.NewGuid();

        entry.RecordSubmission(Now, user);

        Assert.Equal((JournalStatuses.Draft, user, Now), (entry.Status, entry.SubmittedBy, entry.SubmittedAt));
    }

    [Fact]
    public void Approve_RecordsTheApprover()
    {
        var entry = Entry();
        var user = Guid.NewGuid();

        entry.Approve(Now, user);

        Assert.Equal((user, Now), (entry.ApprovedBy, entry.ApprovedAt));
    }

    [Fact]
    public void Reject_RecordsTheRejection()
    {
        var entry = Entry();
        var user = Guid.NewGuid();

        entry.Reject(Now, user, " Wrong account ");

        Assert.Equal((JournalStatuses.Rejected, user, Now, "Wrong account"), (entry.Status, entry.RejectedBy, entry.RejectedAt, entry.RejectionReason));
    }

    [Fact]
    public void Reject_RequiresAReason() =>
        Assert.ThrowsAny<ArgumentException>(() => Entry().Reject(Now, Guid.NewGuid(), " "));

    [Fact]
    public void ReverseOfAndMarkReversed_LinkTheTwoEntries()
    {
        var original = Entry();
        var reversal = Entry();
        var user = Guid.NewGuid();

        reversal.ReverseOf(original.Id);
        original.MarkReversed(Day.AddDays(2), reversal.Id, Now, user);

        Assert.Equal(original.Id, reversal.ReversalJournalEntryId);
        Assert.Equal((JournalStatuses.Reversed, Day.AddDays(2), reversal.Id, Now, user), (original.Status, original.ReversalDate, original.ReversalJournalEntryId, original.ReversedAt, original.ReversedBy));
    }

    private static JournalEntry Entry(Guid? period = null) =>
        new(period ?? Guid.NewGuid(), "JE-1", Day, Day, "Sale", JournalTypes.StatutoryLedger, JournalTypes.Standard);
}
