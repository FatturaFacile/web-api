// <copyright file="ContractRegisterValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.PublicSigning;
using FatturaFacile.Application.ContractRegister.Obligations;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.ContractRegister;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.ContractRegister;

public sealed class ContractRegisterValidatorTests
{
    private static readonly CreateContractObligationCommandValidator CreateValidator = new();
    private static readonly UpdateContractObligationCommandValidator UpdateValidator = new();
    private static readonly CloseContractObligationCommandValidator CloseValidator = new();
    private static readonly ListContractObligationsQueryValidator ListValidator = new();
    private static readonly DeclinePublicContractCommandValidator DeclineValidator = new();

    [Fact]
    public void Create_AndUpdate_NeedTheKindTheTitleAndTheDueDay()
    {
        var create = CreateValidator.Validate(new CreateContractObligationCommand("supplier", Guid.NewGuid()));
        var update = UpdateValidator.Validate(new UpdateContractObligationCommand(Guid.NewGuid()));

        Assert.Equal(["due_date", "title", "type"], Fields(create));
        Assert.Equal(["due_date", "title", "type"], Fields(update));
    }

    [Fact]
    public void Create_AcceptsAFilledForm_AndAMilestoneWithAnAmount()
    {
        var plain = CreateValidator.Validate(Filled(new CreateContractObligationCommand("supplier", Guid.NewGuid())));
        var milestone = CreateValidator.Validate(Filled(new CreateContractObligationCommand("supplier", Guid.NewGuid())) with
        {
            Amount = new Optional<decimal?>(10.25m),
            Currency = new Optional<string?>("CHF"),
            ResponsibleParty = new Optional<string?>("counterparty"),
            RemindDaysBefore = new Optional<int?>(ContractObligation.MaxRemindDaysBefore),
        });

        Assert.True(plain.IsValid);
        Assert.True(milestone.IsValid);
    }

    [Fact]
    public void Create_RejectsWrongValues()
    {
        var command = Filled(new CreateContractObligationCommand("supplier", Guid.NewGuid())) with
        {
            Type = new Optional<string?>("task"),
            Title = new Optional<string?>(new string('t', ContractObligation.TitleMaxLength + 1)),
            Description = new Optional<string?>(new string('d', ContractObligation.DescriptionMaxLength + 1)),
            ResponsibleParty = new Optional<string?>("nobody"),
            Amount = new Optional<decimal?>(-1m),
            Currency = new Optional<string?>("EU"),
            RemindDaysBefore = new Optional<int?>(ContractObligation.MaxRemindDaysBefore + 1),
        };

        var result = CreateValidator.Validate(command);

        Assert.Equal(["amount", "currency", "description", "remind_days_before", "responsible_party", "title", "type"], Fields(result));
    }

    [Fact]
    public void Create_RejectsAnAmountWithoutACurrency_AndTheOtherWayRound_AndTooManyDecimals()
    {
        var amountOnly = CreateValidator.Validate(Filled(new CreateContractObligationCommand("supplier", Guid.NewGuid())) with { Amount = new Optional<decimal?>(5m) });
        var currencyOnly = CreateValidator.Validate(Filled(new CreateContractObligationCommand("supplier", Guid.NewGuid())) with { Currency = new Optional<string?>("EUR") });
        var decimals = CreateValidator.Validate(Filled(new CreateContractObligationCommand("supplier", Guid.NewGuid())) with { Amount = new Optional<decimal?>(1.234m), Currency = new Optional<string?>("EUR") });
        var negativeDays = CreateValidator.Validate(Filled(new CreateContractObligationCommand("supplier", Guid.NewGuid())) with { RemindDaysBefore = new Optional<int?>(-1) });

        Assert.Equal(["currency"], Fields(amountOnly));
        Assert.Equal(["amount"], Fields(currencyOnly));
        Assert.Equal(["amount"], Fields(decimals));
        Assert.Equal(["remind_days_before"], Fields(negativeDays));
    }

    [Fact]
    public void Close_LimitsTheNote_AndOnlyClosesAsCompletedOrWaived()
    {
        var id = Guid.NewGuid();

        Assert.True(CloseValidator.Validate(new CloseContractObligationCommand(id, ContractObligationStatuses.Completed, null)).IsValid);
        Assert.True(CloseValidator.Validate(new CloseContractObligationCommand(id, ContractObligationStatuses.Waived, new string('n', ContractObligation.NoteMaxLength))).IsValid);
        Assert.False(CloseValidator.Validate(new CloseContractObligationCommand(id, ContractObligationStatuses.Waived, new string('n', ContractObligation.NoteMaxLength + 1))).IsValid);
        Assert.False(CloseValidator.Validate(new CloseContractObligationCommand(id, ContractObligationStatuses.Open, null)).IsValid);
    }

    [Fact]
    public void List_AcceptsNoFilters_AndEveryLegacyFilter()
    {
        var owner = Guid.NewGuid().ToString();
        var all = new ContractObligationFilter(ContractKinds.Supplier, Guid.NewGuid().ToString(), ContractObligationTypes.Milestone, ContractObligationStatuses.Open, owner, "3650", "1");

        Assert.True(ListValidator.Validate(new ListContractObligationsQuery(new GridRequest(), ContractObligationFilter.None)).IsValid);
        Assert.True(ListValidator.Validate(new ListContractObligationsQuery(new GridRequest(), all)).IsValid);
        Assert.True(ListValidator.Validate(new ListContractObligationsQuery(new GridRequest(), all with { Overdue = "false", DueWithinDays = "0" })).IsValid);
    }

    [Fact]
    public void List_RejectsWrongFilters()
    {
        var wrong = new ContractObligationFilter("prospect", "1", "task", "late", "x", "many", "maybe");

        var result = ListValidator.Validate(new ListContractObligationsQuery(new GridRequest(), wrong));
        var tooMany = ListValidator.Validate(new ListContractObligationsQuery(new GridRequest(), ContractObligationFilter.None with { DueWithinDays = "3651" }));
        var negative = ListValidator.Validate(new ListContractObligationsQuery(new GridRequest(), ContractObligationFilter.None with { DueWithinDays = "-1" }));

        Assert.Equal(["contract_id", "contract_kind", "due_within_days", "overdue", "owner_user_id", "status", "type"], Fields(result));
        Assert.Equal(["due_within_days"], Fields(tooMany));
        Assert.Equal(["due_within_days"], Fields(negative));
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("1", true)]
    [InlineData("false", false)]
    [InlineData("0", false)]
    [InlineData("maybe", null)]
    [InlineData(null, null)]
    public void ParseSwitch_ReadsTheLegacyBooleans(string? text, bool? expected) =>
        Assert.Equal(expected, ContractObligationFilter.ParseSwitch(text));

    [Fact]
    public void TheFilter_ParsesItsValues_AndIgnoresWhatIsNotSet()
    {
        var id = Guid.NewGuid();
        var filter = new ContractObligationFilter(null, id.ToString(), null, null, id.ToString(), "12", "true");

        Assert.Equal((id, id, 12, true), (filter.ContractGuid(), filter.OwnerGuid(), filter.DueDays(), filter.OverdueOnly()));
        Assert.Equal((null, null, null, false), (ContractObligationFilter.None.ContractGuid(), ContractObligationFilter.None.OwnerGuid(), ContractObligationFilter.None.DueDays(), ContractObligationFilter.None.OverdueOnly()));
    }

    [Fact]
    public void Decline_NeedsAReasonOfAtMost500Characters()
    {
        Assert.True(DeclineValidator.Validate(new DeclinePublicContractCommand("token", "Not acceptable")).IsValid);
        Assert.True(DeclineValidator.Validate(new DeclinePublicContractCommand("token", new string('r', ContractSigner.DeclineReasonMaxLength))).IsValid);
        Assert.False(DeclineValidator.Validate(new DeclinePublicContractCommand("token", null)).IsValid);
        Assert.False(DeclineValidator.Validate(new DeclinePublicContractCommand("token", " ")).IsValid);
        Assert.False(DeclineValidator.Validate(new DeclinePublicContractCommand("token", new string('r', ContractSigner.DeclineReasonMaxLength + 1))).IsValid);
    }

    private static T Filled<T>(T command)
        where T : ContractObligationFields =>
        command with
        {
            Type = new Optional<string?>(ContractObligationTypes.Obligation),
            Title = new Optional<string?>("Deliver"),
            DueDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 31)),
        };

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
