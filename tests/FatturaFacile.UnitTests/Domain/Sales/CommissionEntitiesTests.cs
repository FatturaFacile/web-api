// <copyright file="CommissionEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class CommissionEntitiesTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);
    private static readonly DateOnly End = new(2026, 1, 31);

    [Fact]
    public void SalesTeam_KeepsTheNameAndTheTenant()
    {
        var tenant = Guid.NewGuid();
        var team = new SalesTeam("  North ");

        team.AssignTenant(tenant);

        Assert.Equal(("North", tenant), (team.Name, team.TenantId));
        Assert.ThrowsAny<ArgumentException>(() => new SalesTeam(" "));
        Assert.ThrowsAny<ArgumentException>(() => new SalesTeam(new string('x', SalesTeam.NameMaxLength + 1)));
    }

    [Fact]
    public void SalesRepresentative_StartsActiveAndTakesItsData()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();
        var team = Guid.NewGuid();
        var representative = new SalesRepresentative("R-1", "Rita", 7.5m);

        representative.AssignTenant(tenant);
        representative.LinkUser(user);
        representative.AssignToTeam(team);
        representative.SetContact("rita@example.test", "+41 00", "South");

        Assert.Equal(("R-1", "Rita", 7.5m, true, tenant), (representative.RepCode, representative.Name, representative.DefaultCommissionRate, representative.IsActive, representative.TenantId));
        Assert.Equal((user, team, "rita@example.test", "+41 00", "South"), (representative.UserId, representative.SalesTeamId, representative.Email, representative.Phone, representative.Territory));
        representative.SetActive(false);
        representative.LinkUser(null);
        representative.AssignToTeam(null);
        Assert.Equal((false, null, null), (representative.IsActive, representative.UserId, representative.SalesTeamId));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesRepresentative("R-2", "Neg", -1m));
        Assert.ThrowsAny<ArgumentException>(() => new SalesRepresentative(" ", "Blank", 1m));
    }

    [Fact]
    public void SalesTarget_BelongsToARepresentativeOrToATeam()
    {
        var representative = Guid.NewGuid();
        var team = Guid.NewGuid();

        var agent = new SalesTarget(representative, null, Start, End, 1000m, "eur");
        var group = new SalesTarget(null, team, Start, End, 500m, " chf ");
        group.AssignTenant(Guid.NewGuid());

        Assert.Equal((representative, null, "EUR"), (agent.SalesRepresentativeId, agent.SalesTeamId, agent.Currency));
        Assert.Equal((team, "CHF", 500m), (group.SalesTeamId, group.Currency, group.TargetAmount));
        Assert.NotNull(group.TenantId);
        Assert.ThrowsAny<ArgumentException>(() => new SalesTarget(representative, team, Start, End, 1m, "EUR"));
        Assert.ThrowsAny<ArgumentException>(() => new SalesTarget(null, null, Start, End, 1m, "EUR"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesTarget(representative, null, End, Start, 1m, "EUR"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesTarget(representative, null, Start, End, 0m, "EUR"));
        Assert.ThrowsAny<ArgumentException>(() => new SalesTarget(representative, null, Start, End, 1m, "EURO"));
        Assert.ThrowsAny<ArgumentException>(() => new SalesTarget(representative, null, Start, End, 1m, " "));
    }

    [Fact]
    public void SalesCommissionSetting_StoresTheAccounts()
    {
        var setting = new SalesCommissionSetting();
        var expense = Guid.NewGuid();
        var payable = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        Assert.Null(setting.ExpenseAccountId);
        setting.SetAccounts(expense, payable);
        setting.AssignTenant(tenant);

        Assert.Equal((expense, payable, tenant), (setting.ExpenseAccountId, setting.PayableAccountId, setting.TenantId));
    }

    [Theory]
    [InlineData("1000", "10", "100")]
    [InlineData("-250.55", "7.5", "-18.79")]
    [InlineData("33.33", "3.33", "1.11")]
    [InlineData("0.05", "10", "0.01")]
    public void SalesCommission_RoundsTheCommissionAwayFromZero(string baseAmount, string rate, string expected)
    {
        var parsedBase = decimal.Parse(baseAmount, CultureInfo.InvariantCulture);
        var parsedRate = decimal.Parse(rate, CultureInfo.InvariantCulture);
        var parsedExpected = decimal.Parse(expected, CultureInfo.InvariantCulture);
        var commission = new SalesCommission(Guid.NewGuid(), Guid.NewGuid(), parsedBase, parsedRate);

        Assert.Equal(parsedExpected, commission.CommissionAmount);
        Assert.Equal(parsedExpected, SalesCommission.Calculate(parsedBase, parsedRate));
    }

    [Fact]
    public void SalesCommission_FollowsItsStatement()
    {
        var statement = Guid.NewGuid();
        var commission = new SalesCommission(Guid.NewGuid(), Guid.NewGuid(), 100m, 10m);
        commission.AssignTenant(Guid.NewGuid());
        Assert.Equal((SalesCommission.StatusAccrued, null), (commission.Status, commission.CommissionStatementId));

        commission.JoinStatement(statement);
        commission.Approve();
        Assert.Equal((SalesCommission.StatusApproved, statement), (commission.Status, commission.CommissionStatementId));

        var at = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc);
        commission.MarkPaid(at);
        Assert.Equal((SalesCommission.StatusPaid, at), (commission.Status, commission.PaidAt));
    }

    [Fact]
    public void Statement_GoesFromDraftToApprovedToPaid()
    {
        var by = Guid.NewGuid();
        var approvedAt = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc);
        var paidAt = approvedAt.AddDays(5);
        var statement = NewStatement();
        statement.AssignTenant(Guid.NewGuid());
        Assert.Equal((SalesCommissionStatement.StatusDraft, SalesCommissionStatement.LedgerNotPosted, false), (statement.Status, statement.LedgerStatus, statement.IsPendingPosting));

        statement.Approve(by, approvedAt);
        Assert.Equal((SalesCommissionStatement.StatusApproved, SalesCommissionStatement.LedgerPending, by, approvedAt, true), (statement.Status, statement.LedgerStatus, statement.ApprovedBy, statement.ApprovedAt, statement.IsPendingPosting));

        statement.MarkPaid(paidAt);
        Assert.Equal((SalesCommissionStatement.StatusPaid, paidAt), (statement.Status, statement.PaidAt));
    }

    [Fact]
    public void Statement_RefusesTheWrongTransitions()
    {
        var statement = NewStatement();
        var at = DateTime.UtcNow;

        Assert.Equal(SalesCommissionStatement.NotApprovedCode, Assert.Throws<BusinessRuleViolationException>(() => statement.MarkPaid(at)).Code);
        Assert.Equal(SalesCommissionStatement.NotPendingCode, Assert.Throws<BusinessRuleViolationException>(statement.EnsurePendingPosting).Code);
        statement.Approve(null, at);
        Assert.Equal(SalesCommissionStatement.NotDraftCode, Assert.Throws<BusinessRuleViolationException>(() => statement.Approve(null, at)).Code);
        statement.EnsurePendingPosting();
    }

    [Fact]
    public void Statement_RecordsTheLedgerOutcome()
    {
        var entry = Guid.NewGuid();
        var statement = NewStatement();
        statement.Approve(null, DateTime.UtcNow);

        statement.RecordLedgerError("Refused");
        Assert.Equal(("Refused", SalesCommissionStatement.LedgerPending), (statement.LedgerError, statement.LedgerStatus));

        statement.MarkPosted(entry);
        Assert.Equal((SalesCommissionStatement.LedgerPosted, entry, null), (statement.LedgerStatus, statement.JournalEntryId, statement.LedgerError));
        Assert.ThrowsAny<ArgumentException>(() => statement.RecordLedgerError(" "));
        Assert.ThrowsAny<ArgumentException>(() => new SalesCommissionStatement(Guid.NewGuid(), Start, End, " ", 0m, 0m));
    }

    private static SalesCommissionStatement NewStatement() =>
        new(Guid.NewGuid(), Start, End, "EUR", 1000m, 100m);
}
