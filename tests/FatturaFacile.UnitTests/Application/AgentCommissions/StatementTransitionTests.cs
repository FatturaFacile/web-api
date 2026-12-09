// <copyright file="StatementTransitionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class StatementTransitionTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);

    private static readonly DateOnly End = new(2026, 3, 31);

    [Fact]
    public async Task ADraft_IsApprovedByTheCallerAtTheCurrentInstant()
    {
        var (world, _, statement, _) = await DrawnAsync();

        var dto = await world.Approver.Handle(new ApproveStatementCommand(statement.Id), CancellationToken.None);

        Assert.Equal(StatementStatuses.Approved, dto.Status);
        Assert.Equal(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc), dto.ApprovedAt);
        Assert.Equal(world.ActorId, statement.ApprovedBy);
        Assert.Equal(2, world.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Approver.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task OnlyADraftIsApproved_AndAMissingStatementIsNotFound()
    {
        var (world, _, statement, _) = await DrawnAsync();
        statement.Approve(world.ActorId, world.Clock.Object.UtcNow);

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => world.Approver.Handle(new ApproveStatementCommand(statement.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => world.Approver.Handle(new ApproveStatementCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(StatementErrors.OnlyDraftCanBeApproved, conflict.Code);
        Assert.Equal(StatementErrors.NotFound, missing.Code);
    }

    [Fact]
    public async Task ThePayout_IsBlockedWhileACollectionIsNoLongerReconciled()
    {
        var (world, _, statement, entries) = await DrawnAsync();
        entries[0].ApplyEligibility(0m, 400m, 0.4m, 0.4m, EntryStatuses.PartiallyEligible);
        world.Lines.Items.Add(CloneLine(world.Lines.Items[0], statement.Id));

        var approval = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.Approver.Handle(new ApproveStatementCommand(statement.Id), CancellationToken.None));
        statement.Approve(null, world.Clock.Object.UtcNow);
        var payment = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.Payer.Handle(new PayStatementCommand { Id = statement.Id }, CancellationToken.None));

        Assert.Equal(StatementErrors.PayoutBlocked, approval.Code);
        Assert.Equal("A-1", approval.Parameters["invoices"]);
        Assert.Contains("A-1", approval.Message, StringComparison.Ordinal);
        Assert.Equal(StatementErrors.PayoutBlocked, payment.Code);
        Assert.Equal(StatementStatuses.Approved, statement.Status);
    }

    [Fact]
    public async Task ALineWhoseEntryIsGone_DoesNotBlockThePayout()
    {
        var (world, _, statement, entries) = await DrawnAsync();
        _ = world.Entries.Items.Remove(entries[0]);

        var dto = await world.Approver.Handle(new ApproveStatementCommand(statement.Id), CancellationToken.None);

        Assert.Equal(StatementStatuses.Approved, dto.Status);
    }

    [Theory]
    [InlineData(StatementStatuses.Draft)]
    [InlineData(StatementStatuses.Approved)]
    public async Task ADraftOrApprovedStatement_IsVoidedAndGivesBackLinesAndBalance(string status)
    {
        var (world, _, statement, entries) = await DrawnAsync();
        if (string.Equals(status, StatementStatuses.Approved, StringComparison.Ordinal))
        {
            statement.Approve(null, world.Clock.Object.UtcNow);
        }

        var dto = await world.Voider.Handle(new VoidStatementCommand(statement.Id), CancellationToken.None);

        Assert.Equal(StatementStatuses.Void, dto.Status);
        Assert.Equal(0m, entries[0].SettledAmount);
        Assert.Equal(EntryStatuses.Eligible, entries[0].Status);
        var balance = world.Balances.Items.Single();
        Assert.Equal(0m, balance.CommissionYtd);
        Assert.Equal(0m, balance.EnasarcoAgentYtd);
        Assert.Equal(0m, balance.FirrYtd);
        Assert.Null(balance.Massimale);
        Assert.Null(balance.Minimale);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Voider.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task AnEntryThatIsNotSettled_KeepsItsStatusWhenTheStatementIsVoided()
    {
        var (world, _, statement, entries) = await DrawnAsync();
        entries[0].ApplyEligibility(0m, 1000m, 1m, 1m, EntryStatuses.PartiallyEligible);
        _ = world.Entries.Items.Remove(entries[1]);
        world.Balances.Items.Clear();

        _ = await world.Voider.Handle(new VoidStatementCommand(statement.Id), CancellationToken.None);

        Assert.Equal(EntryStatuses.PartiallyEligible, entries[0].Status);
        Assert.Empty(world.Balances.Updated);
    }

    [Theory]
    [InlineData(StatementStatuses.Invoiced)]
    [InlineData(StatementStatuses.Paid)]
    [InlineData(StatementStatuses.Void)]
    public async Task AnInvoicedPaidOrVoidStatement_CannotBeVoided(string status)
    {
        var (world, _, statement, _) = await DrawnAsync();
        statement.Status = status;

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => world.Voider.Handle(new VoidStatementCommand(statement.Id), CancellationToken.None));

        Assert.Equal(StatementErrors.CannotVoid, conflict.Code);
    }

    [Fact]
    public async Task TheCommissionInvoice_IsNumberedAndStoredWithTheFigures()
    {
        var (world, agent, statement, _) = await DrawnAsync();
        statement.Approve(null, world.Clock.Object.UtcNow);
        var command = new PrepareSelfBillingCommand { Id = statement.Id };

        var dto = await world.SelfBiller.Handle(command, CancellationToken.None);

        Assert.Equal(StatementStatuses.Invoiced, dto.Status);
        Assert.Equal("AF-2026-00001", dto.SelfBillingNumber);
        Assert.Equal(new DateOnly(2026, 6, 15), dto.SelfBillingDate);
        var payload = dto.SelfBillingPayload!.Value;
        Assert.Equal("agent_commission_invoice", payload.GetProperty("document_kind").GetString());
        Assert.Equal("EC-2026-00001", payload.GetProperty("statement_number").GetString());
        Assert.Equal("2026-01-01", payload.GetProperty("period").GetProperty("from").GetString());
        Assert.Equal("Anna", payload.GetProperty("agent").GetProperty("name").GetString());
        Assert.Equal("enasarco", payload.GetProperty("agent").GetProperty("fiscal_regime").GetString());
        Assert.Equal("1400.00", payload.GetProperty("taxable_amount").GetString());
        Assert.Equal("22.0000", payload.GetProperty("vat_rate").GetString());
        Assert.Equal("1708.00", payload.GetProperty("document_total").GetString());
        Assert.Equal("23.0000", payload.GetProperty("withholding_rate").GetString());
        Assert.Equal("1441.68", payload.GetProperty("net_payable").GetString());
        Assert.Equal(2, payload.GetProperty("lines").GetArrayLength());
        Assert.Equal("A-1", payload.GetProperty("lines")[0].GetProperty("invoice_number").GetString());
        Assert.Equal(agent.Id, statement.AgentProfileId);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.SelfBiller.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task TheNumberOfTheCommissionInvoice_FollowsTheYearOfItsDate()
    {
        var (world, agent, first, _) = await DrawnAsync();
        first.Approve(null, world.Clock.Object.UtcNow);
        _ = await world.SelfBiller.Handle(new PrepareSelfBillingCommand { Id = first.Id }, CancellationToken.None);
        _ = world.AddEntry(agent, "A-3", 2000m, 200m, new DateOnly(2026, 5, 5));
        var second = await world.GenerateAsync(agent, new DateOnly(2026, 4, 1), new DateOnly(2026, 6, 30));
        second.Approve(null, world.Clock.Object.UtcNow);
        var third = new Statement(agent.Id, "EC-2026-00099", PeriodTypes.Custom, new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31), "CHF") { Status = StatementStatuses.Approved };
        third.EnsureIdentity();
        world.Statements.Items.Add(third);

        var next = await world.SelfBiller.Handle(new PrepareSelfBillingCommand { Id = second.Id }, CancellationToken.None);
        var dated = await world.SelfBiller.Handle(new PrepareSelfBillingCommand { Id = third.Id, Date = new(new DateOnly(2027, 1, 9)) }, CancellationToken.None);

        Assert.Equal("AF-2026-00002", next.SelfBillingNumber);
        Assert.Equal("AF-2027-00001", dated.SelfBillingNumber);
        Assert.Equal(new DateOnly(2027, 1, 9), dated.SelfBillingDate);
        Assert.Equal("0.00", dated.SelfBillingPayload!.Value.GetProperty("taxable_amount").GetString());
        Assert.Equal(JsonValueKind.Null, dated.SelfBillingPayload.Value.GetProperty("vat_rate").ValueKind);
    }

    [Fact]
    public async Task TheCommissionInvoice_NeedsAnApprovedStatementAndAnAgentPaidByInvoice()
    {
        var (world, agent, statement, _) = await DrawnAsync();

        var draft = await Assert.ThrowsAsync<ConflictException>(() => world.SelfBiller.Handle(new PrepareSelfBillingCommand { Id = statement.Id }, CancellationToken.None));
        statement.Approve(null, world.Clock.Object.UtcNow);
        agent.SettlementChannel = SettlementChannels.Salary;
        var salary = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.SelfBiller.Handle(new PrepareSelfBillingCommand { Id = statement.Id }, CancellationToken.None));
        world.Profiles.Items.Clear();
        var gone = await Assert.ThrowsAsync<EntityNotFoundException>(() => world.SelfBiller.Handle(new PrepareSelfBillingCommand { Id = statement.Id }, CancellationToken.None));

        Assert.Equal(StatementErrors.OnlyApprovedCanBeInvoiced, draft.Code);
        Assert.Equal(StatementErrors.SettledOnSalary, salary.Code);
        Assert.Equal("agent_commissions_agent_not_found", gone.Code);
    }

    [Theory]
    [InlineData(StatementStatuses.Approved)]
    [InlineData(StatementStatuses.Invoiced)]
    public async Task AnApprovedOrInvoicedStatement_IsPaidNowOrOnTheGivenDay(string status)
    {
        var (world, _, statement, _) = await DrawnAsync();
        statement.Status = status;

        var now = await world.Payer.Handle(new PayStatementCommand { Id = statement.Id, Reference = new("WIRE-1") }, CancellationToken.None);
        statement.Status = status;
        var dated = await world.Payer.Handle(new PayStatementCommand { Id = statement.Id, PaidOn = new(new DateOnly(2026, 6, 1)) }, CancellationToken.None);

        Assert.Equal(StatementStatuses.Paid, now.Status);
        Assert.Equal("WIRE-1", now.PaymentReference);
        Assert.Equal(new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), dated.PaidAt);
        Assert.Null(dated.PaymentReference);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Payer.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task TheDefaultPaymentInstant_IsNow()
    {
        var (world, _, statement, _) = await DrawnAsync();
        statement.Approve(null, world.Clock.Object.UtcNow);

        var paid = await world.Payer.Handle(new PayStatementCommand { Id = statement.Id, Reference = new("WIRE-1") }, CancellationToken.None);

        Assert.Equal(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc), paid.PaidAt);
        Assert.Equal("WIRE-1", paid.PaymentReference);
    }

    [Theory]
    [InlineData(StatementStatuses.Draft)]
    [InlineData(StatementStatuses.Paid)]
    [InlineData(StatementStatuses.Void)]
    public async Task OnlyAnApprovedOrInvoicedStatement_IsPaid(string status)
    {
        var (world, _, statement, _) = await DrawnAsync();
        statement.Status = status;

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => world.Payer.Handle(new PayStatementCommand { Id = statement.Id }, CancellationToken.None));

        Assert.Equal(StatementErrors.OnlyApprovedCanBePaid, conflict.Code);
    }

    [Fact]
    public async Task TheStatement_IsEmailedToTheAgentWithItsPdf()
    {
        var (world, _, statement, _) = await DrawnAsync();

        var dto = await world.Sender.Handle(new SendStatementCommand { Id = statement.Id }, CancellationToken.None);

        var mail = Assert.Single(world.Mailer.Sent);
        Assert.Equal("anna@agents.test", mail.Recipient);
        Assert.Equal("Commission statement EC-2026-00001", mail.Subject);
        Assert.Equal(
            "Please find attached commission statement EC-2026-00001 for the period 2026-01-01 to 2026-03-31. Net payable: 1'441.68 CHF.",
            mail.Body);
        Assert.Equal("statement-EC-2026-00001.pdf", mail.AttachmentName);
        Assert.StartsWith("%PDF-1.4", Encoding.Latin1.GetString(mail.Attachment.Span), StringComparison.Ordinal);
        Assert.Equal(1, dto.SentCount);
        Assert.Equal("anna@agents.test", dto.SentTo);
        Assert.Equal(new DateTime(2026, 6, 15, 9, 0, 0, DateTimeKind.Utc), dto.SentAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.Sender.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task TheDispatchCanGoToAnotherAddress_AndIsCountedEveryTime()
    {
        var (world, _, statement, _) = await DrawnAsync();
        var command = new SendStatementCommand { Id = statement.Id, Recipient = new("studio@agents.test"), Locale = new("de") };

        _ = await world.Sender.Handle(command, CancellationToken.None);
        var again = await world.Sender.Handle(command, CancellationToken.None);

        Assert.Equal(["studio@agents.test", "studio@agents.test"], world.Mailer.Sent.Select(m => m.Recipient));
        Assert.Equal(2, again.SentCount);
        world.Translator.Verify(
            t => t.TranslateAsync("agent_commissions.statement.mail_subject", It.Is<LocaleCode?>(l => l != null && l.ToString().StartsWith("de", StringComparison.Ordinal)), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }

    [Fact]
    public async Task AStatementWithoutARecipient_IsRefused_AndAFailedDispatchIsNotRecorded()
    {
        var (world, _, statement, _) = await DrawnAsync();
        world.Representatives.Items.Single().SetContact(null, null, null);

        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => world.Sender.Handle(new SendStatementCommand { Id = statement.Id }, CancellationToken.None));
        world.Representatives.Items.Single().SetContact("anna@agents.test", null, null);
        world.Mailer.Failure = new ServiceUnavailableException("agent_commissions_statement_mail_unavailable", "No transport.");
        var failure = await Assert.ThrowsAsync<ServiceUnavailableException>(() => world.Sender.Handle(new SendStatementCommand { Id = statement.Id }, CancellationToken.None));

        Assert.Equal(StatementErrors.NoRecipient, refusal.Code);
        Assert.Equal("agent_commissions_statement_mail_unavailable", failure.Code);
        Assert.Equal(0, statement.SentCount);
        Assert.Null(statement.SentAt);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => world.Sender.Handle(new SendStatementCommand { Id = Guid.NewGuid() }, CancellationToken.None));
    }

    [Fact]
    public async Task ThePdf_HasTheNumberOfTheStatementAsItsName()
    {
        var (world, _, statement, _) = await DrawnAsync();
        var handler = new GetStatementPdfQueryHandler(world.Reader, world.Renderer);

        var file = await handler.Handle(new GetStatementPdfQuery(statement.Id), CancellationToken.None);

        Assert.Equal("application/pdf", file.ContentType);
        Assert.Equal("statement-EC-2026-00001.pdf", file.FileName);
        var text = Encoding.Latin1.GetString(file.Content.Span);
        Assert.StartsWith("%PDF-1.4", text, StringComparison.Ordinal);
        Assert.Contains("Commission statement EC-2026-00001", text, StringComparison.Ordinal);
        Assert.Contains("Agent: Anna", text, StringComparison.Ordinal);
        Assert.Contains("A-1 | 2026-02-10 | Cantina Rossi | Invoiced | 10'000.00 | 10.00 | 1'000.00", text, StringComparison.Ordinal);
        Assert.Contains("Net payable: 1'441.68 CHF", text, StringComparison.Ordinal);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetStatementPdfQuery(Guid.NewGuid()), CancellationToken.None));
    }

    private static StatementLine CloneLine(StatementLine line, Guid statementId)
    {
        var copy = new StatementLine(statementId, line.EntryId, line.InvoiceId, line.Role, line.AccrualBasis, line.CommissionAmount);
        copy.SetInvoice(line.InvoiceNumber, line.InvoiceDate, line.CustomerName);
        return copy;
    }

    private static async Task<(StatementsHarness World, AgentProfile Agent, Statement Statement, CommissionEntry[] Entries)> DrawnAsync()
    {
        var world = new StatementsHarness();
        world.AddStatutoryParameters();
        var agent = world.AddAgent("Anna");
        var first = world.AddEntry(agent, "A-1", 10000m, 1000m, new DateOnly(2026, 2, 10));
        var second = world.AddEntry(agent, "B-2", 4000m, 400m, new DateOnly(2026, 3, 5), role: EntryRoles.ParentOverride);
        var statement = await world.GenerateAsync(agent, Start, End);
        return (world, agent, statement, [first, second]);
    }
}
