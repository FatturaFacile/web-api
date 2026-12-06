// <copyright file="CommissionValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Commissions;

public sealed class CommissionValidatorsTests
{
    private readonly CommissionsHarness _kit = new();

    [Fact]
    public async Task Settings_RequireBothAccountsThatExist()
    {
        var known = Guid.NewGuid();
        var unknown = Guid.NewGuid();
        _kit.Accounts.Setup(a => a.ExistsAsync(unknown, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var validator = new SaveCommissionSettingsCommandValidator(_kit.Accounts.Object);

        var valid = await validator.ValidateAsync(Settings(known, known));
        var empty = await validator.ValidateAsync(new SaveCommissionSettingsCommand());
        var invalid = await validator.ValidateAsync(Settings(unknown, unknown));

        Assert.True(valid.IsValid);
        Assert.Equal(["expense_account_id", "payable_account_id"], Fields(empty));
        Assert.Equal(["expense_account_id", "payable_account_id"], Fields(invalid));
        Assert.Throws<ArgumentNullException>(() => new SaveCommissionSettingsCommandValidator(null!));
    }

    [Fact]
    public async Task Team_RequiresANameAndKnownRepresentatives()
    {
        var rita = _kit.AddRepresentative();
        var validator = new CreateSalesTeamCommandValidator(_kit.Representatives);

        var valid = await validator.ValidateAsync(Team("North", rita.Id.ToString()));
        var noName = await validator.ValidateAsync(new CreateSalesTeamCommand());
        var longName = await validator.ValidateAsync(Team(new string('x', 121)));
        var badIds = await validator.ValidateAsync(Team("North", "not-a-uuid", Guid.NewGuid().ToString(), rita.Id.ToString()));

        Assert.True(valid.IsValid);
        Assert.Equal(["name"], Fields(noName));
        Assert.Equal(["name"], Fields(longName));
        Assert.Equal(["sales_representative_ids.0", "sales_representative_ids.1"], Fields(badIds));
        Assert.Throws<ArgumentNullException>(() => new CreateSalesTeamCommandValidator(null!));
    }

    [Fact]
    public async Task Target_NeedsOneOwnerAndTheFields()
    {
        var rita = _kit.AddRepresentative();
        var team = _kit.AddTeam();
        var validator = new SaveSalesTargetCommandValidator(_kit.Representatives, _kit.Teams);

        var agent = await validator.ValidateAsync(Target(rita.Id, null));
        var group = await validator.ValidateAsync(Target(null, team.Id));
        var neither = await validator.ValidateAsync(Target(null, null));
        var both = await validator.ValidateAsync(Target(rita.Id, team.Id));
        var unknown = await validator.ValidateAsync(Target(Guid.NewGuid(), null));
        var unknownTeam = await validator.ValidateAsync(Target(null, Guid.NewGuid()));
        var empty = await validator.ValidateAsync(new SaveSalesTargetCommand { SalesTeamId = new Optional<Guid?>(team.Id) });

        Assert.True(agent.IsValid);
        Assert.True(group.IsValid);
        Assert.Equal(["sales_representative_id"], Fields(neither));
        Assert.Equal(["sales_representative_id"], Fields(both));
        Assert.Equal(["sales_representative_id"], Fields(unknown));
        Assert.Equal(["sales_team_id"], Fields(unknownTeam));
        Assert.Equal(["currency", "period_end", "period_start", "target_amount"], Fields(empty));
        Assert.Throws<ArgumentNullException>(() => new SaveSalesTargetCommandValidator(null!, _kit.Teams));
        Assert.Throws<ArgumentNullException>(() => new SaveSalesTargetCommandValidator(_kit.Representatives, null!));
    }

    [Fact]
    public async Task Target_RefusesAReversedPeriodANonPositiveAmountAndABadCurrency()
    {
        var rita = _kit.AddRepresentative();
        var validator = new SaveSalesTargetCommandValidator(_kit.Representatives, _kit.Teams);

        var reversed = await validator.ValidateAsync(Target(rita.Id, null) with { PeriodEnd = new Optional<DateOnly?>(new DateOnly(2025, 12, 31)) });
        var zero = await validator.ValidateAsync(Target(rita.Id, null) with { TargetAmount = new Optional<decimal?>(0m) });
        var currency = await validator.ValidateAsync(Target(rita.Id, null) with { Currency = new Optional<string?>("EURO") });

        Assert.Equal(["period_end"], Fields(reversed));
        Assert.Equal(["target_amount"], Fields(zero));
        Assert.Equal(["currency"], Fields(currency));
    }

    [Fact]
    public async Task Accrual_RequiresAPeriod()
    {
        var validator = new AccrueCommissionsCommandValidator();

        var valid = await validator.ValidateAsync(new AccrueCommissionsCommand { From = Date(1), To = Date(31) });
        var empty = await validator.ValidateAsync(new AccrueCommissionsCommand());
        var reversed = await validator.ValidateAsync(new AccrueCommissionsCommand { From = Date(31), To = Date(1) });
        var onlyEnd = await validator.ValidateAsync(new AccrueCommissionsCommand { To = Date(1) });

        Assert.True(valid.IsValid);
        Assert.Equal(["from", "to"], Fields(empty));
        Assert.Equal(["to"], Fields(reversed));
        Assert.Equal(["from"], Fields(onlyEnd));
    }

    [Fact]
    public async Task Statement_RequiresAPeriodAndAKnownRepresentativeWhenSent()
    {
        var rita = _kit.AddRepresentative();
        var validator = new CreateCommissionStatementCommandValidator(_kit.Representatives);

        var valid = await validator.ValidateAsync(Statement(rita.Id));
        var missing = await validator.ValidateAsync(new CreateCommissionStatementCommand { From = Date(1), To = Date(31) });
        var empty = await validator.ValidateAsync(new CreateCommissionStatementCommand());
        var unknown = await validator.ValidateAsync(Statement(Guid.NewGuid()));
        var nulled = await validator.ValidateAsync(Statement(null));

        Assert.True(valid.IsValid);
        Assert.True(missing.IsValid);
        Assert.Equal(["from", "to"], Fields(empty));
        Assert.Equal(["sales_representative_id"], Fields(unknown));
        Assert.Equal(["sales_representative_id"], Fields(nulled));
        Assert.Throws<ArgumentNullException>(() => new CreateCommissionStatementCommandValidator(null!));
    }

    [Fact]
    public void List_AcceptsTheKnownStatusesAndWellFormedRepresentatives()
    {
        var validator = new ListCommissionStatementsQueryValidator();

        Assert.True(validator.Validate(new ListCommissionStatementsQuery(GridRequest.Default)).IsValid);
        Assert.True(validator.Validate(new ListCommissionStatementsQuery(GridRequest.Default, " draft ", Guid.NewGuid())).IsValid);
        Assert.True(validator.Validate(new ListCommissionStatementsQuery(GridRequest.Default, " ")).IsValid);
        Assert.Equal(["status"], Fields(validator.Validate(new ListCommissionStatementsQuery(GridRequest.Default, "unknown"))));
        Assert.Equal(["sales_representative_id"], Fields(validator.Validate(new ListCommissionStatementsQuery(GridRequest.Default, null, Guid.Empty))));
    }

    [Theory]
    [InlineData("2026-01-01", "2026-01-31", true)]
    [InlineData("2026-01-31", "2026-01-31", true)]
    [InlineData("2026-02-01", "2026-01-31", false)]
    [InlineData("01/01/2026", "2026-01-31", false)]
    [InlineData("2026-01-01", "31-01-2026", false)]
    [InlineData(null, "2026-01-31", false)]
    [InlineData("2026-01-01", "", false)]
    public void Attainment_RequiresAWellFormedPeriod(string? from, string? to, bool valid) =>
        Assert.Equal(valid, new GetSalesTargetAttainmentQueryValidator().Validate(new GetSalesTargetAttainmentQuery(from, to)).IsValid);

    [Fact]
    public void Attainment_NamesTheFieldsThatFail()
    {
        var validator = new GetSalesTargetAttainmentQueryValidator();

        Assert.Equal(["from", "to"], Fields(validator.Validate(new GetSalesTargetAttainmentQuery(null, null))));
        Assert.Equal(["to"], Fields(validator.Validate(new GetSalesTargetAttainmentQuery("2026-02-01", "2026-01-01"))));
        Assert.Equal(["from"], Fields(validator.Validate(new GetSalesTargetAttainmentQuery("nope", "2026-01-01"))));
    }

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static Optional<DateOnly?> Date(int day) => new(new DateOnly(2026, 1, day));

    private static SaveCommissionSettingsCommand Settings(Guid expense, Guid payable) => new()
    {
        ExpenseAccountId = new Optional<Guid?>(expense),
        PayableAccountId = new Optional<Guid?>(payable),
    };

    private static CreateSalesTeamCommand Team(string name, params string[] representatives) => new()
    {
        Name = new Optional<string?>(name),
        SalesRepresentativeIds = new Optional<IReadOnlyList<string>?>(representatives),
    };

    private static SaveSalesTargetCommand Target(Guid? representative, Guid? team) => new()
    {
        SalesRepresentativeId = new Optional<Guid?>(representative),
        SalesTeamId = new Optional<Guid?>(team),
        PeriodStart = Date(1),
        PeriodEnd = new Optional<DateOnly?>(new DateOnly(2026, 3, 31)),
        TargetAmount = new Optional<decimal?>(1000m),
        Currency = new Optional<string?>("EUR"),
    };

    private static CreateCommissionStatementCommand Statement(Guid? representative) => new()
    {
        SalesRepresentativeId = new Optional<Guid?>(representative),
        From = Date(1),
        To = Date(31),
    };
}
