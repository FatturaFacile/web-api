// <copyright file="ReceivablesCoreCreditEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class ReceivablesCoreCreditEntitiesTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Profile_StoresTheLimitTheEvaluationAndTheHold()
    {
        var customer = Guid.NewGuid();
        var user = Guid.NewGuid();
        var profile = new CustomerCreditProfile(customer);
        var tenant = Guid.NewGuid();

        profile.AssignTenant(tenant);
        profile.SetLimit(500m, user);
        profile.ApplyEvaluation(new CreditEvaluation(10m, 20m, 30m, 5m, 2, 40, CreditStatuses.Hold, CreditStatuses.RiskHigh, true, "over"), Now);

        Assert.Equal((customer, tenant, 500m, user), (profile.CustomerId, profile.TenantId, profile.CreditLimit, profile.EvaluatedBy));
        Assert.Equal((10m, 20m, 30m, 5m, 2, 40), (profile.UsedCredit, profile.PendingOrdersAmount, profile.TotalExposure, profile.OverdueAmount, profile.OverdueInvoicesCount, profile.MaxOverdueDays));
        Assert.Equal((CreditStatuses.Hold, CreditStatuses.RiskHigh, true, "over", Now), (profile.CreditStatus, profile.RiskRating, profile.IsCreditHold, profile.HoldReason, profile.LastEvaluatedAt));

        profile.SetHold(hold: false, "ignored");
        Assert.False(profile.IsCreditHold);
        Assert.Null(profile.HoldReason);
        profile.SetHold(hold: true, "manual");
        Assert.Equal("manual", profile.HoldReason);
    }

    [Fact]
    public void Profile_RejectsANegativeLimitAndANullEvaluation()
    {
        var profile = new CustomerCreditProfile(Guid.NewGuid());

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => profile.SetLimit(-1m, evaluatedBy: null));
        _ = Assert.Throws<ArgumentNullException>(() => profile.ApplyEvaluation(null!, Now));
        Assert.Equal((CreditStatuses.Good, CreditStatuses.RiskLow), (profile.CreditStatus, profile.RiskRating));
    }

    [Fact]
    public void CreditLimit_AppliesTermsAndConvertsToCalculatorRecords()
    {
        var customer = Guid.NewGuid();
        var limit = new CreditLimit(customer, "eur", 1000m, new DateOnly(2026, 1, 1));
        var terms = new CreditLimitTerms("chf", 2000m, 1000m, " Insurer ", " P-1 ", 80m, 30, 50m, CreditReactionPolicy.BlockOrder, new DateOnly(2026, 2, 1), new DateOnly(2026, 12, 31), true, " note ");

        limit.Apply(terms);

        Assert.Equal(("CHF", 2000m, 1000m, "Insurer", "P-1"), (limit.Currency, limit.GrantedLimit, limit.InsuredLimit, limit.InsurerName, limit.PolicyNumber));
        Assert.Equal((80m, 30, 50m, "block_order", "note"), (limit.CoveragePercentage, limit.MaxOverdueDays, limit.OverdueToleranceAmount, limit.ReactionPolicy, limit.Notes));
        Assert.Equal(800m, limit.InsuredCover());
        Assert.Equal(terms with { Currency = "CHF", InsurerName = "Insurer", PolicyNumber = "P-1", Notes = "note" }, limit.ToTerms());
        var record = limit.ToCalculatorLimit();
        Assert.Equal((limit.Id, customer, 800m, CreditReactionPolicy.BlockOrder), (record.Id, record.CustomerId, record.InsuredCover, record.ReactionPolicy));
    }

    [Fact]
    public void CreditLimit_IsEffectiveInsideItsPeriodOnlyWhileActive()
    {
        var limit = new CreditLimit(Guid.NewGuid(), "EUR", 0m, new DateOnly(2026, 3, 1));

        Assert.False(limit.IsEffectiveOn(new DateOnly(2026, 2, 28)));
        Assert.True(limit.IsEffectiveOn(new DateOnly(2030, 1, 1)));
        limit.CloseOn(new DateOnly(2026, 3, 31));
        Assert.True(limit.IsEffectiveOn(new DateOnly(2026, 3, 31)));
        Assert.False(limit.IsEffectiveOn(new DateOnly(2026, 4, 1)));
        limit.Apply(limit.ToTerms() with { IsActive = false, ValidTo = null });
        Assert.False(limit.IsEffectiveOn(new DateOnly(2026, 3, 10)));
    }

    [Fact]
    public void CreditLimit_RejectsInvalidValues()
    {
        var customer = Guid.NewGuid();
        var day = new DateOnly(2026, 1, 1);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new CreditLimit(customer, "EU", 1m, day));
        _ = Assert.Throws<ArgumentException>(() => new CreditLimit(customer, " ", 1m, day));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new CreditLimit(customer, "EUR", -1m, day));
        _ = Assert.Throws<ArgumentNullException>(() => new CreditLimit(customer, "EUR", 1m, day).Apply(null!));
    }

    [Fact]
    public void Override_ExpiresRevokesAndCoversScopes()
    {
        var user = Guid.NewGuid();
        var creditOverride = new CustomerCreditOverride(Guid.NewGuid(), "order", "Key account", user);

        Assert.True(creditOverride.IsActiveAt(Now));
        creditOverride.ExpireAt(Now.AddHours(1));
        Assert.True(creditOverride.IsActiveAt(Now));
        Assert.False(creditOverride.IsActiveAt(Now.AddHours(2)));
        Assert.True(creditOverride.Covers(CreditScope.Order));
        Assert.False(creditOverride.Covers(CreditScope.DeliveryNote));
        Assert.True(new CustomerCreditOverride(Guid.NewGuid(), "all", "x", user).Covers(CreditScope.DeliveryNote));
        var record = creditOverride.ToCalculatorOverride();
        Assert.Equal((CreditScope.Order, user.ToString()), (record.Scope, record.AuthorizedBy));

        creditOverride.Revoke(Now, user, "done");

        Assert.Equal((Now, user, "done"), (creditOverride.RevokedAt, creditOverride.RevokedBy, creditOverride.RevokeReason));
        Assert.False(creditOverride.IsActiveAt(Now));
        creditOverride.AssignTenant(user);
        Assert.Equal(user, creditOverride.TenantId);
    }

    [Fact]
    public void Hold_StartsActiveAndIsReleased()
    {
        var user = Guid.NewGuid();
        var hold = new SalesOrderHold(Guid.NewGuid(), CreditStatuses.HoldTypeCreditLimit, "Over limit", Now);

        hold.PlacedByUser(user);
        Assert.True(hold.IsActive);
        Assert.Equal((user, "Over limit", Now), (hold.PlacedBy, hold.HoldReason, hold.PlacedAt));

        hold.Release(Now.AddDays(1), user, "ok");

        Assert.False(hold.IsActive);
        Assert.Equal((CreditStatuses.HoldReleased, Now.AddDays(1), user, "ok"), (hold.Status, hold.ReleasedAt, hold.ReleasedBy, hold.ReleaseNotes));
        hold.AssignTenant(user);
        Assert.Equal(user, hold.TenantId);
    }

    [Fact]
    public void CreditStatuses_ExposeTheWireValues()
    {
        Assert.Equal(["good", "warning", "hold", "blocked"], [CreditStatuses.Good, CreditStatuses.Warning, CreditStatuses.Hold, CreditStatuses.Blocked]);
        Assert.Equal(["block", "warn", "off"], [CreditStatuses.ModeBlock, CreditStatuses.ModeWarn, CreditStatuses.ModeOff]);
        Assert.Equal("critical", CreditStatuses.RiskCritical);
        Assert.Equal("medium", CreditStatuses.RiskMedium);
    }

    [Fact]
    public void SalesOrder_ConfirmsWithTheCreditVerdict()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-1", new DateOnly(2026, 1, 1), "EUR");

        order.Confirm(Now, CreditStatuses.OrderWarning, "Close to the limit");

        Assert.Equal((SalesOrderStatus.Confirmed, CreditStatuses.OrderWarning, "Close to the limit", Now), (order.Status, order.CreditStatus, order.CreditHoldReason, order.ConfirmedAt));
        _ = Assert.Throws<ArgumentException>(() => order.Confirm(Now, " "));
    }

    [Fact]
    public void SalesOrder_CreditHoldIsPlacedAndReleased()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-2", new DateOnly(2026, 1, 1), "EUR");

        order.PlaceOnCreditHold("Over limit");

        Assert.Equal((SalesOrderStatus.OnHold, CreditStatuses.OrderOnHold, "Over limit"), (order.Status, order.CreditStatus, order.CreditHoldReason));
        order.ReleaseCreditHold(Now);
        Assert.Equal((SalesOrderStatus.Confirmed, CreditStatuses.OrderApproved, null, Now), (order.Status, order.CreditStatus, order.CreditHoldReason, order.ConfirmedAt));
        order.ReleaseCreditHold(Now.AddDays(1));
        Assert.Equal((SalesOrderStatus.Confirmed, Now), (order.Status, order.ConfirmedAt));
        _ = Assert.Throws<ArgumentException>(() => order.PlaceOnCreditHold(" "));
    }

    [Fact]
    public void SalesOrder_RecordsACreditCheck()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-3", new DateOnly(2026, 1, 1), "EUR");

        order.RecordCreditCheck(CreditStatuses.OrderApproved, null);

        Assert.Equal((CreditStatuses.OrderApproved, null), (order.CreditStatus, order.CreditHoldReason));
        _ = Assert.Throws<ArgumentException>(() => order.RecordCreditCheck(" ", null));
    }
}
