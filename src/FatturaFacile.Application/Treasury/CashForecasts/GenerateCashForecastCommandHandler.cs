// <copyright file="GenerateCashForecastCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashForecasts;

/// <summary>
/// Handles <see cref="GenerateCashForecastCommand"/> (Laravel "CashForecastService::generateForecast"): finds the scenario, creating the
/// baseline of the tenant when the code is new, opens the forecast with the cash of the active bank accounts in the accounting currency,
/// adds the lines of the open invoices due in the horizon and evaluates the deficit against the minimum liquidity.
/// </summary>
/// <param name="scenarios">The scenarios.</param>
/// <param name="forecasts">The forecasts.</param>
/// <param name="lines">The lines.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="lineBuilder">The builder of the operational lines.</param>
/// <param name="accountingCurrency">The accounting currency of the tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateCashForecastCommandHandler(
    IRepository<ForecastScenario> scenarios,
    IRepository<CashForecast> forecasts,
    IRepository<CashForecastLine> lines,
    IRepository<BankAccount> bankAccounts,
    CashForecastLineBuilder lineBuilder,
    AccountingCurrency accountingCurrency,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateCashForecastCommand, CashForecastDto>
{
    /// <summary>The name of the baseline scenario created on demand.</summary>
    public const string BaselineScenarioName = "Standard Baseline Liquidity Scenario";

    private const string NumberAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int NumberSuffixLength = 6;

    /// <inheritdoc/>
    public Task<CashForecastDto> Handle(GenerateCashForecastCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string NewNumber(DateOnly day) =>
        "FCST-" + day.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-" + RandomNumberGenerator.GetString(NumberAlphabet, NumberSuffixLength);

    private async Task<CashForecastDto> HandleCoreAsync(GenerateCashForecastCommand command, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var code = command.ScenarioCode.Value is { Length: > 0 } sent ? sent : ForecastScenario.BaselineCode;
        var horizon = command.HorizonDays.Value ?? CashForecastHorizons.Default;
        var calculationDate = command.CalculationDate.Value ?? today;
        var currency = await accountingCurrency.CodeAsync(cancellationToken).ConfigureAwait(false);

        var scenario = (await scenarios.ListAsync(s => s.Code == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (scenario is null)
        {
            scenario = new ForecastScenario(code, BaselineScenarioName);
            scenario.MarkBaseline();
            await scenarios.AddAsync(scenario, cancellationToken).ConfigureAwait(false);
        }

        var accounts = await bankAccounts.ListAsync(a => a.IsActive && a.Currency == currency, cancellationToken).ConfigureAwait(false);
        var opening = Math.Round(accounts.Sum(a => a.CurrentBalance), 2, MidpointRounding.AwayFromZero);
        var forecast = new CashForecast(scenario.Id, NewNumber(today), calculationDate, horizon, opening, CashForecast.DefaultMinLiquidityThreshold);
        var built = await lineBuilder.BuildAsync(forecast, currency, calculationDate.AddDays(horizon), cancellationToken).ConfigureAwait(false);
        CashForecastEvaluator.Evaluate(forecast, built);
        await forecasts.AddAsync(forecast, cancellationToken).ConfigureAwait(false);
        foreach (var line in built)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            // Another request created the scenario of this code first.
            throw TreasuryErrors.KeyInProgress();
        }

        return CashForecastPresenter.Present(forecast);
    }
}
