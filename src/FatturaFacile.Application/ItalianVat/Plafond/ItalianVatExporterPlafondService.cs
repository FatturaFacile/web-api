// <copyright file="ItalianVatExporterPlafondService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The plafond of the company as a habitual exporter (Laravel "HabitualExporterPlafondService"): the export turnover of the sales
/// register against the purchases without VAT (nature N3.5) of the purchases register.
/// </summary>
/// <param name="entries">The register line repository.</param>
/// <param name="clock">The clock.</param>
public sealed class ItalianVatExporterPlafondService(IRepository<ItalianVatRegisterEntry> entries, IDateTimeProvider clock)
{
    private const decimal Full = 100m;

    private const decimal WarningThreshold = 80m;

    private static readonly List<string> ExportNatures = ["N3.1", "N3.2", "N3.3", "N3.4"];

    private static readonly List<string> IntentNatures = ["N3.5"];

    /// <summary>
    /// Computes the plafond at a date; nothing is saved.
    /// </summary>
    /// <param name="mode">The mode; calendar year when not given.</param>
    /// <param name="asOf">The date; today when not given.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    public async Task<ItalianVatExporterPlafondDto> AssessAsync(string? mode, DateOnly? asOf, CancellationToken cancellationToken)
    {
        var chosen = mode ?? ItalianVatPlafondModes.CalendarYear;
        var day = asOf ?? DateOnly.FromDateTime(clock.UtcNow);
        var mobile = string.Equals(chosen, ItalianVatPlafondModes.MobileTwelveMonths, StringComparison.Ordinal);
        var (reference, usage) = Periods(mobile, day);

        var turnover = await SumAsync(ItalianVatVocabulary.Sales, reference, ExportNatures, cancellationToken).ConfigureAwait(false);
        var plafond = turnover < 0m ? 0m : ItalianVatMoney.Round2(turnover);
        var used = ItalianVatMoney.Round2(await SumAsync(ItalianVatVocabulary.Purchases, usage, IntentNatures, cancellationToken).ConfigureAwait(false));
        var residual = ItalianVatMoney.Round2(plafond - used);
        var exceeded = residual < 0m;
        var percentage = UsageOf(plafond, used);

        return new ItalianVatExporterPlafondDto(
            chosen,
            day,
            reference,
            usage,
            ItalianVatMoney.Round2(turnover),
            plafond,
            used,
            exceeded ? 0m : residual,
            percentage,
            StatusOf(exceeded, plafond, used, percentage),
            exceeded,
            exceeded ? ItalianVatMoney.Round2(used - plafond) : 0m,
            exceeded ? Deadline(day) : null,
            PeriodKeyOf(mobile, day));
    }

    private static decimal UsageOf(decimal plafond, decimal used) => plafond switch
    {
        > 0m => ItalianVatMoney.Round2(used * Full / plafond),
        _ => used > 0m ? Full : 0m,
    };

    private static string PeriodKeyOf(bool mobile, DateOnly day) => mobile
        ? string.Create(CultureInfo.InvariantCulture, $"M{day.Year:D4}-{day.Month:D2}")
        : string.Create(CultureInfo.InvariantCulture, $"Y{day.Year}");

    private static string StatusOf(bool exceeded, decimal plafond, decimal used, decimal percentage) => exceeded switch
    {
        true => "exceeded",
        false when used == plafond && plafond > 0m => "exhausted",
        false => percentage >= WarningThreshold ? "warning" : "ok",
    };

    private static (ItalianVatDateRange Reference, ItalianVatDateRange Usage) Periods(bool mobile, DateOnly day)
    {
        if (mobile)
        {
            var monthStart = new DateOnly(day.Year, day.Month, 1);
            return (
                new ItalianVatDateRange(monthStart.AddMonths(-12), monthStart.AddDays(-1)),
                new ItalianVatDateRange(monthStart.AddMonths(-11), monthStart.AddMonths(1).AddDays(-1)));
        }

        return (
            new ItalianVatDateRange(new DateOnly(day.Year - 1, 1, 1), new DateOnly(day.Year - 1, 12, 31)),
            new ItalianVatDateRange(new DateOnly(day.Year, 1, 1), day));
    }

    private static DateOnly Deadline(DateOnly day)
    {
        var next = day.AddMonths(1);
        return new DateOnly(next.Year, next.Month, 15);
    }

    private async Task<decimal> SumAsync(string registerType, ItalianVatDateRange period, List<string> natures, CancellationToken cancellationToken)
    {
        var from = period.From;
        var to = period.To;
        var lines = await entries.ListAsync(
            e => e.RegisterType == registerType && e.EntryDate >= from && e.EntryDate <= to && e.VatNature != null,
            cancellationToken).ConfigureAwait(false);
        return lines.Where(line => natures.Contains(line.VatNature!)).Sum(line => line.TaxableAmount);
    }
}
