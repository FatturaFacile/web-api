// <copyright file="RebateProposalsUnitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Promotions;
using FatturaFacile.Application.Rebates.Proposals;
using FatturaFacile.Application.Rebates.Settlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Rebates;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Rebates;

public sealed class RebateProposalsUnitTests
{
    private static readonly Guid Id = Guid.CreateVersion7();

    private static readonly DateOnly Day = new(2027, 4, 1);

    [Fact]
    public void TheGuard_AllowsTheStatusesOfTheStep_AndTheVersionTheCallerRead()
    {
        var proposal = Proposal();
        string[] draft = [RebateSettlementStatuses.Draft];

        RebateSettlementGuard.Assert(proposal, draft, default);
        RebateSettlementGuard.Assert(proposal, draft, new Optional<int?>(1));
        var status = Assert.Throws<FieldRuleViolationException>(() => RebateSettlementGuard.Assert(proposal, [RebateSettlementStatuses.Approved], default));
        var version = Assert.Throws<FieldRuleViolationException>(() => RebateSettlementGuard.Assert(proposal, draft, new Optional<int?>(7)));

        Assert.Equal((RebateErrors.SettlementInvalidTransitionCode, "status"), (status.Code, status.Field));
        Assert.Equal((RebateErrors.SettlementVersionConflictCode, "version"), (version.Code, version.Field));
        Assert.Throws<ArgumentNullException>(() => RebateSettlementGuard.Assert(null!, draft, default));
        Assert.Throws<ArgumentNullException>(() => RebateSettlementGuard.Assert(proposal, null!, default));
    }

    [Fact]
    public void TheErrors_CarryTheirCodeFieldAndParameters()
    {
        Assert.Equal(RebateErrors.SettlementNotFoundCode, RebateErrors.SettlementNotFound().Code);
        Assert.Equal(RebateErrors.PromotionNotFoundCode, RebateErrors.PromotionNotFound().Code);
        Assert.Equal(("agreement", RebateErrors.SettlementPurchaseOnlyCode), (RebateErrors.SettlementPurchaseOnly().Field, RebateErrors.SettlementPurchaseOnly().Code));
        Assert.Equal("passive_invoice_id", RebateErrors.SettlementInvoiceRequired().Field);
        Assert.Equal("passive_invoice_id", RebateErrors.SettlementInvoiceNotFound().Field);
        Assert.Equal("vat_account_id", RebateErrors.SettlementVatAccountRequired().Field);
        Assert.Equal("ends_on", RebateErrors.PromotionPeriod().Field);
        Assert.Equal("discount_value", RebateErrors.PromotionPercentageMax().Field);
        var balance = RebateErrors.SettlementInsufficientBalance(12.2m);
        Assert.Equal("12.20", balance.Parameters["open"]);
        Assert.Contains("12.20", balance.Message, StringComparison.Ordinal);
        Assert.Equal("approved", RebateErrors.SettlementInvalidTransition("approved").Parameters["status"]);
    }

    [Fact]
    public void ThePresenter_ShowsAProposalWithItsLines_AndAPromotionWithItsState()
    {
        var proposal = Proposal();
        var late = new RebateSettlementLine(proposal.Id, RebateSettlementLineTypes.Invoice, Id, "FA-2", Day.AddDays(2), 20m, 2m);
        var early = new RebateSettlementLine(proposal.Id, RebateSettlementLineTypes.Contribution, passiveInvoiceId: null, "Flyer", Day, 10m, 10m);
        var promotion = new RebatePromotion("P", "Promo", new RebatePromotionTerms(RebateDiscountTypes.FixedAmount, 4m, ProductId: null, ContactId: null, MinQuantity: null, Day, Day.AddDays(5), Notes: null));

        var shown = RebatePresenter.Present(proposal, agreement: null, accruals: null, [late, early]);
        var promoted = RebatePresenter.Present(promotion, Day.AddDays(9));

        Assert.Equal(["contribution", "invoice"], shown.Lines!.Select(l => l.LineType));
        Assert.Equal((RebateExecutionModes.ChargeInvoice, 61m, 22m, 11m, 1), (shown.ExecutionMode, shown.GrossAmount, shown.TaxRate, shown.TaxAmount, shown.Version));
        Assert.Equal((RebatePromotionStates.Expired, "P", 4m), (promoted.State, promoted.Code, promoted.DiscountValue));
        Assert.Null(RebatePresenter.Present(proposal, agreement: null, accruals: null).Lines);
        Assert.Throws<ArgumentNullException>(() => RebatePresenter.PresentLine(null!));
        Assert.Throws<ArgumentNullException>(() => RebatePresenter.Present(null!, Day));
    }

    [Fact]
    public void ThePromotionRules_RequireTheMainFieldsOnCreation_AndTheCapOfAPercentage()
    {
        var created = new List<FluentValidation.Results.ValidationFailure>();
        var changed = new List<FluentValidation.Results.ValidationFailure>();
        var capped = new List<FluentValidation.Results.ValidationFailure>();
        var backwards = new List<FluentValidation.Results.ValidationFailure>();

        RebatePromotionRules.Check(created, new CreateRebatePromotionCommand(), creating: true);
        RebatePromotionRules.Check(changed, new UpdateRebatePromotionCommand(Id), creating: false);
        RebatePromotionRules.Check(capped, new CreateRebatePromotionCommand { DiscountType = new Optional<string?>("percentage"), DiscountValue = new Optional<decimal?>(101m) }, creating: false);
        RebatePromotionRules.Check(backwards, new CreateRebatePromotionCommand { StartsOn = new Optional<DateOnly?>(Day), EndsOn = new Optional<DateOnly?>(Day.AddDays(-1)) }, creating: true);

        Assert.Equal(["code", "name", "discount_type", "discount_value", "starts_on", "ends_on"], created.Select(f => f.PropertyName));
        Assert.Empty(changed);
        Assert.Equal("discount_value", Assert.Single(capped).PropertyName);
        Assert.Contains(backwards, f => string.Equals(f.PropertyName, "ends_on", StringComparison.Ordinal));
        Assert.Throws<ArgumentNullException>(() => RebatePromotionRules.Check(created, null!, creating: true));
    }

    [Fact]
    public void TheStepRules_OnlyCheckTheVersion()
    {
        var failures = new List<FluentValidation.Results.ValidationFailure>();

        RebateSettlementStepValidatorRules.Check(failures, new SubmitRebateSettlementCommand(Id) { Version = new Optional<int?>(0) });
        RebateSettlementStepValidatorRules.Check(failures, new SubmitRebateSettlementCommand(Id));

        Assert.Equal("version", Assert.Single(failures).PropertyName);
        Assert.Throws<ArgumentNullException>(() => RebateSettlementStepValidatorRules.Check(failures, null!));
    }

    [Fact]
    public async Task TheHandlers_RefuseAMissingRequest()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ProposeRebateSettlementCommandHandler(null!, null!, null!, null!, null!, null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new SubmitRebateSettlementCommandHandler(null!, null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ApproveRebateSettlementCommandHandler(null!, null!, null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new CancelRebateSettlementCommandHandler(null!, null!, null!, null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ExecuteRebateSettlementCommandHandler(null!, null!, null!, null!, null!, null!, null!, null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetRebateSettlementProposalQueryHandler(null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListRebateSettlementProposalsQueryHandler(null!, null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreateRebatePromotionCommandHandler(null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new UpdateRebatePromotionCommandHandler(null!, null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeleteRebatePromotionCommandHandler(null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetRebatePromotionQueryHandler(null!, null!).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListRebatePromotionsQueryHandler(null!, null!, null!).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task TheServices_RefuseMissingArguments()
    {
        var target = new RebateSetOffTarget(null!);
        var builder = new RebateProposalLineBuilder(null!, null!, null!, null!);
        var reader = new RebateProposalReader(null!, null!, null!);
        var lookups = new RebatePromotionLookups(null!, null!, null!);
        var proposal = Proposal();

        await Assert.ThrowsAsync<ArgumentNullException>(() => target.FindAsync(null!, null, 1m, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => builder.BuildAsync(null!, Agreement(), [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => builder.BuildAsync(proposal, null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => builder.BuildAsync(proposal, Agreement(), null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.PresentAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => lookups.CheckAsync(null!, new CreateRebatePromotionCommand(), null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => lookups.CheckAsync([], null!, null, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => new ProposeRebateSettlementCommandValidator(null!));
        Assert.Throws<ArgumentNullException>(() => new CreateRebatePromotionCommandValidator(null!));
        Assert.Throws<ArgumentNullException>(() => new UpdateRebatePromotionCommandValidator(null!));
    }

    [Fact]
    public async Task TheSetOffTarget_NeedsAnInvoice()
    {
        var target = new RebateSetOffTarget(null!);

        var missing = await Assert.ThrowsAsync<FieldRuleViolationException>(() => target.FindAsync(Agreement(), invoiceId: null, 1m, CancellationToken.None));

        Assert.Equal(RebateErrors.SettlementInvoiceRequiredCode, missing.Code);
    }

    [Fact]
    public void TheRegistration_AddsTheProposalServices()
    {
        var services = new ServiceCollection().AddRebates();

        Assert.Contains(services, d => d.ServiceType == typeof(RebateSetOffTarget));
        Assert.Contains(services, d => d.ServiceType == typeof(RebateProposalLineBuilder));
        Assert.Contains(services, d => d.ServiceType == typeof(RebateProposalReader));
        Assert.Contains(services, d => d.ServiceType == typeof(RebatePromotionLookups));
    }

    [Fact]
    public void TheGridColumns_ListTheNewColumns()
    {
        Assert.True(RebatePromotionGridColumns.Map.TryGet("discount_type", out _));
        Assert.True(RebateSettlementGridColumns.Map.TryGet("execution_mode", out _));
    }

    private static RebateSettlement Proposal() =>
        RebateSettlement.Propose(Id, new RebateProposalTerms(50m, 22m, 11m, "EUR", RebateExecutionModes.ChargeInvoice, PassiveInvoiceId: null, Day), notes: null);

    private static RebateAgreement Agreement() =>
        new("C", "N", new RebateAgreementTerms { ContactId = Id, StartsOn = Day, EndsOn = Day.AddDays(30) });
}
