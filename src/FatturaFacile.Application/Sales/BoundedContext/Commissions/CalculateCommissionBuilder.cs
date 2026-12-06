// <copyright file="CalculateCommissionBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Commissions;

/// <summary>
/// Builds an agent commission statement (Laravel "CalculateAgentCommissionStatementHandler"): applies the progressive commission
/// tiers to the commissionable base, scales the result by the split percentage and, for an Italian agent, computes the Enasarco
/// shares (8.5% for the company and 8.5% withheld from the agent) and the FIRR accrual (4%).
/// </summary>
/// <param name="clock">The clock.</param>
public sealed class CalculateCommissionBuilder(IDateTimeProvider clock) : ISbcRecordBuilder<CalculateCommissionCommand, SbcCommissionStatement>
{
    private const string ItalyCode = "IT";
    private const decimal EnasarcoShare = 8.5m;
    private const decimal FirrRate = 4m;
    private const decimal DefaultRate = 5m;

    /// <summary>
    /// Computes the gross commission of a base over progressive tiers: each tier takes the slice of the base up to its limit
    /// ("up_to", open ended when absent) at its rate ("rate_pct").
    /// </summary>
    /// <param name="commissionableBase">The commissionable base.</param>
    /// <param name="tiers">The tiers, in order.</param>
    /// <returns>The gross commission before the split.</returns>
    public static decimal GrossCommission(decimal commissionableBase, IEnumerable<JsonElement> tiers)
    {
        ArgumentNullException.ThrowIfNull(tiers);
        var remaining = commissionableBase;
        var previousLimit = 0m;
        var gross = 0m;
        foreach (var tier in tiers)
        {
            if (remaining <= 0m)
            {
                break;
            }

            var limit = SbcJson.TryNumber(tier, "up_to");
            var rate = SbcJson.Number(tier, "rate_pct", DefaultRate);
            var slice = limit is { } upTo ? Math.Min(remaining, Math.Max(0m, upTo - previousLimit)) : remaining;
            gross += slice * rate / 100m;
            remaining -= slice;
            previousLimit = limit ?? previousLimit;
        }

        return gross;
    }

    /// <inheritdoc/>
    public Task<SbcCommissionStatement> BuildAsync(CalculateCommissionCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var jurisdiction = command.AgentJurisdiction.Value!.ToUpperInvariant();
        var italian = string.Equals(jurisdiction, ItalyCode, StringComparison.Ordinal);
        var currency = (command.Currency.Value ?? (italian ? "EUR" : "CHF")).ToUpperInvariant();
        var commissionableBase = SbcMoney.Normalize(command.CommissionableBase.Value ?? 0m);
        var split = command.SplitOverridePct.Value ?? 100m;
        var tiers = SbcJson.HasItems(command.TierRules.Value) ? command.TierRules.Value!.Value : DefaultTiers();
        var gross = SbcMoney.Percentage(SbcMoney.Normalize(GrossCommission(SbcMoney.ToCents(commissionableBase), SbcJson.Items(tiers))), split);
        var enasarcoCompany = italian ? SbcMoney.Percentage(gross, EnasarcoShare) : 0m;
        var enasarcoAgent = italian ? SbcMoney.Percentage(gross, EnasarcoShare) : 0m;
        var firr = italian ? SbcMoney.Percentage(gross, FirrRate) : 0m;
        var statement = new SbcCommissionStatement
        {
            StatementNumber = command.StatementNumber.Value ?? SbcCodes.Next("EC-", 6),
            AgentName = command.AgentName.Value!,
            AgentJurisdiction = jurisdiction,
            AccrualBasis = command.AccrualBasis.Value!,
            PeriodLabel = command.PeriodLabel.Value ?? clock.UtcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture),
            Currency = currency,
            CommissionableBase = SbcMoney.ToCents(commissionableBase),
            TierRules = tiers.GetRawText(),
            SplitOverridePct = SbcMoney.Round(split, 2),
            GrossCommissionAmount = SbcMoney.ToCents(gross),
            EnasarcoCompanyAmount = SbcMoney.ToCents(enasarcoCompany),
            EnasarcoAgentWithholding = SbcMoney.ToCents(enasarcoAgent),
            FirrAccrualAmount = SbcMoney.ToCents(firr),
            NetPayableAmount = SbcMoney.ToCents(SbcMoney.Normalize(gross - enasarcoAgent)),
            Status = "calculated",
        };
        return Task.FromResult(statement);
    }

    private static JsonElement DefaultTiers() => JsonSerializer.Deserialize<JsonElement>(new JsonArray(
        Tier(50_000m, 5m),
        Tier(150_000m, 7m),
        Tier(upTo: null, rate: 9m)).ToJsonString());

    private static JsonObject Tier(decimal? upTo, decimal rate) => new() { ["up_to"] = upTo, ["rate_pct"] = rate };
}
