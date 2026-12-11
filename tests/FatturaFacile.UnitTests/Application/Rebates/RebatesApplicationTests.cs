// <copyright file="RebatesApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates;
using FatturaFacile.Application.Rebates.Agreements;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Contributions;
using FatturaFacile.Domain.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Rebates;

public sealed class RebatesApplicationTests
{
    private static readonly Guid Id = Guid.CreateVersion7();

    public static RebateTierInput Tier(decimal? threshold, decimal? rate, decimal? flat = null) =>
        new(new Optional<decimal?>(threshold), new Optional<decimal?>(rate), new Optional<decimal?>(flat));

    public static IReadOnlyList<string> Fields(Action<List<ValidationFailure>> check)
    {
        var failures = new List<ValidationFailure>();
        check(failures);
        return [.. failures.Select(f => f.PropertyName)];
    }

    public static CreateRebateAgreementCommand ValidCreate() =>
        new()
        {
            Code = new Optional<string?>("C"),
            Name = new Optional<string?>("N"),
            Direction = new Optional<string?>("sales"),
            ContactId = new Optional<Guid?>(Id),
            StartsOn = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            EndsOn = new Optional<DateOnly?>(new DateOnly(2027, 12, 31)),
            Tiers = new Optional<IReadOnlyList<RebateTierInput>?>([Tier(0m, 1m)]),
        };

    [Fact]
    public void TheErrors_CarryTheirCodesAndFields()
    {
        Assert.IsType<EntityNotFoundException>(RebateErrors.AgreementNotFound());
        Assert.IsType<EntityNotFoundException>(RebateErrors.ContributionNotFound());
        var rules = new (FieldRuleViolationException Error, string Code, string Field)[]
        {
            (RebateErrors.AgreementLocked(), RebateErrors.AgreementLockedCode, "agreement"),
            (RebateErrors.AgreementVersionConflict(), RebateErrors.AgreementVersionConflictCode, "version"),
            (RebateErrors.AgreementPeriod(), RebateErrors.AgreementPeriodCode, "ends_on"),
            (RebateErrors.AgreementNotDraft(), RebateErrors.AgreementNotDraftCode, "agreement"),
            (RebateErrors.AgreementTiersRequired(), RebateErrors.AgreementTiersRequiredCode, "tiers"),
            (RebateErrors.AgreementBonusRequired(), RebateErrors.AgreementBonusRequiredCode, "fixed_bonus_target"),
            (RebateErrors.AgreementContributionsRequired(), RebateErrors.AgreementContributionsRequiredCode, "contributions"),
            (RebateErrors.AgreementNotActive(), RebateErrors.AgreementNotActiveCode, "agreement"),
            (RebateErrors.AgreementDeleteDraftOnly(), RebateErrors.AgreementDeleteDraftOnlyCode, "agreement"),
            (RebateErrors.ContributionAgreementClosed(), RebateErrors.ContributionAgreementClosedCode, "agreement"),
            (RebateErrors.ContributionLocked(), RebateErrors.ContributionLockedCode, "contribution"),
        };

        Assert.All(rules, rule => Assert.Equal((rule.Code, rule.Field), (rule.Error.Code, rule.Error.Field)));
        Assert.Equal(RebateErrors.AgreementNotFoundCode, RebateErrors.AgreementNotFound().Code);
        Assert.Equal(RebateErrors.ContributionNotFoundCode, RebateErrors.ContributionNotFound().Code);
    }

    [Fact]
    public void TheAgreementForm_AcceptsAValidCreation()
    {
        var command = ValidCreate();

        Assert.Empty(Fields(f => RebateAgreementRules.Check(f, command, creating: true)));
    }

    [Fact]
    public void TheAgreementForm_RequiresTheCoreFieldsOnCreation_ButOnlySentFieldsOnChange()
    {
        var empty = new CreateRebateAgreementCommand();
        var change = new UpdateRebateAgreementCommand(Id) { Name = new Optional<string?>(value: null), Tiers = new Optional<IReadOnlyList<RebateTierInput>?>(value: null) };

        var creation = Fields(f => RebateAgreementRules.Check(f, empty, creating: true));
        var update = Fields(f => RebateAgreementRules.Check(f, change, creating: false));
        var untouched = Fields(f => RebateAgreementRules.Check(f, new UpdateRebateAgreementCommand(Id), creating: false));

        Assert.Equivalent(new[] { "code", "name", "direction", "contact_id", "starts_on", "ends_on", "tiers" }, creation);
        Assert.Equivalent(new[] { "name", "tiers" }, update);
        Assert.Empty(untouched);
    }

    [Fact]
    public void TheAgreementForm_ChecksTheFixedBonusAndTheEndDate()
    {
        var bonus = ValidCreate() with { RebateType = new Optional<string?>("fixed_bonus"), EndsOn = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)) };
        var complete = ValidCreate() with { RebateType = new Optional<string?>("fixed_bonus"), FixedBonusTarget = new Optional<decimal?>(10m), FixedBonusAmount = new Optional<decimal?>(1m) };

        Assert.Equivalent(new[] { "fixed_bonus_target", "ends_on" }, Fields(f => RebateAgreementRules.Check(f, bonus, creating: true)));
        Assert.Empty(Fields(f => RebateAgreementRules.Check(f, complete, creating: true)));
        Assert.Throws<ArgumentNullException>(() => RebateAgreementRules.Check(null!, complete, creating: true));
        Assert.Throws<ArgumentNullException>(() => RebateAgreementRules.Check([], null!, creating: true));
    }

    [Fact]
    public void TheAgreementForm_ChecksTheScaleOfTiers()
    {
        var absentOfOtherKind = ValidCreate() with { RebateType = new Optional<string?>("marketing_contribution"), Tiers = default };
        var nullOfOtherKind = ValidCreate() with { RebateType = new Optional<string?>("marketing_contribution"), Tiers = new Optional<IReadOnlyList<RebateTierInput>?>(value: null) };
        var empty = ValidCreate() with { Tiers = new Optional<IReadOnlyList<RebateTierInput>?>([]) };
        var distinct = ValidCreate() with { Tiers = new Optional<IReadOnlyList<RebateTierInput>?>([Tier(10m, 1m), Tier(10.001m, 2m)]) };
        var tooMany = ValidCreate() with { Tiers = new Optional<IReadOnlyList<RebateTierInput>?>([.. Enumerable.Range(0, 21).Select(i => Tier(i, 1m))]) };
        var rows = ValidCreate() with { Tiers = new Optional<IReadOnlyList<RebateTierInput>?>([Tier(-1m, 101m, -1m), new RebateTierInput(default, default, default)]) };

        Assert.Empty(Fields(f => RebateAgreementRules.Check(f, absentOfOtherKind, creating: true)));
        Assert.Equal(["tiers"], Fields(f => RebateAgreementRules.Check(f, nullOfOtherKind, creating: true)));
        Assert.Equal(["tiers"], Fields(f => RebateAgreementRules.Check(f, empty, creating: true)));
        Assert.Equal(["tiers"], Fields(f => RebateAgreementRules.Check(f, distinct, creating: true)));
        Assert.Equal(["tiers"], Fields(f => RebateAgreementRules.Check(f, tooMany, creating: true)));
        Assert.Equivalent(new[] { "tiers.0.threshold_amount", "tiers.0.rate_percent", "tiers.0.flat_amount", "tiers.1.threshold_amount", "tiers.1.rate_percent" }, Fields(f => RebateAgreementRules.Check(f, rows, creating: true)));
    }

    [Fact]
    public void TheContributionForm_RequiresEveryFieldOnCreation_AndRefusesBadValues()
    {
        var none = default(Optional<string?>);
        var kind = new Optional<string?>("gift");
        var description = new Optional<string?>(new string('d', 201));
        var amount = new Optional<decimal?>(0m);
        var due = new Optional<DateOnly?>(value: null);

        var creation = Fields(f => RebateContributionRules.Check(f, none, none, default, default, creating: true));
        var change = Fields(f => RebateContributionRules.Check(f, kind, description, amount, due, creating: false));
        var untouched = Fields(f => RebateContributionRules.Check(f, none, none, default, default, creating: false));
        var valid = Fields(f => RebateContributionRules.Check(f, new Optional<string?>("listing"), new Optional<string?>("Fee"), new Optional<decimal?>(1m), new Optional<DateOnly?>(new DateOnly(2027, 1, 1)), creating: true));

        Assert.Equivalent(new[] { "kind", "description", "amount", "due_on" }, creation);
        Assert.Equivalent(new[] { "kind", "description", "amount", "due_on" }, change);
        Assert.Empty(untouched);
        Assert.Empty(valid);
    }

    [Fact]
    public async Task TheListFilters_AreValidated()
    {
        var validator = new ListRebateAgreementsQueryValidator();
        var request = new GridRequest();

        var good = await validator.ValidateAsync(new ListRebateAgreementsQuery(request, "sales", "draft", Id.ToString(), "abc"));
        var empty = await validator.ValidateAsync(new ListRebateAgreementsQuery(request, null, null, null, null));
        var bad = await validator.ValidateAsync(new ListRebateAgreementsQuery(request, "up", "gone", "x", new string('s', 101)));

        Assert.True(good.IsValid);
        Assert.True(empty.IsValid);
        Assert.Equivalent(new[] { "direction", "status", "contact_id", "search" }, bad.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void TheModule_RegistersItsServices()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddRebates());
        Assert.Contains(services, d => d.ServiceType == typeof(RebateAgreementReader));
        Assert.Contains(services, d => d.ServiceType == typeof(RebateAgreementLookups));
        Assert.Contains(services, d => d.ServiceType == typeof(RebateTierSync));
        Assert.Throws<ArgumentNullException>(() => RebatesRegistration.AddRebates(null!));
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(CreateRebateContributionCommand)));
    }

    [Fact]
    public void TheUpdateValidators_AreBuiltFromTheirLookups()
    {
        Assert.Throws<ArgumentNullException>(() => new CreateRebateAgreementCommandValidator(null!));
        Assert.Throws<ArgumentNullException>(() => new UpdateRebateAgreementCommandValidator(null!));
        Assert.IsType<IValidator<CreateRebateContributionCommand>>(new CreateRebateContributionCommandValidator(), exactMatch: false);
        Assert.IsType<IValidator<UpdateRebateContributionCommand>>(new UpdateRebateContributionCommandValidator(), exactMatch: false);
    }
}
