// <copyright file="ExpenseRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>The format rules and the pricing of expense reports.</summary>
public static class ExpenseRules
{
    /// <summary>The most lines in one report.</summary>
    public const int MaxItems = 200;

    /// <summary>Checks a report as sent.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The report.</param>
    public static void Report(ICollection<ValidationFailure> failures, SaveExpenseReportCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "title", command.Title, Presence.Required, 200);
        var hasStart = ContractRules.Filled(failures, "period_start", command.PeriodStart, Presence.Required);
        var hasEnd = ContractRules.Filled(failures, "period_end", command.PeriodEnd, Presence.Required);
        if (hasStart && hasEnd && command.PeriodEnd.Value!.Value < command.PeriodStart.Value!.Value)
        {
            ContractRules.Add(failures, "period_end", "The period end field must be a date after or equal to period start.");
        }

        ContractRules.OneOf(failures, "currency", command.Currency, Presence.Required, PrjExpenseVocabulary.Currencies);
        if (command.HasItems.Value != true)
        {
            ContractRules.Add(failures, "items", "The items field must be present.");
        }

        if (command.Items.Count > MaxItems)
        {
            ContractRules.Add(failures, "items", "The items field must not have more than 200 items.");
        }

        var currency = command.Currency.Value ?? string.Empty;
        for (var index = 0; index < command.Items.Count; index++)
        {
            CheckLine(failures, string.Create(CultureInfo.InvariantCulture, $"items.{index}."), command.Items[index], currency);
        }
    }

    /// <summary>Checks the reason of a rejection.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The rejection.</param>
    public static void Rejection(ICollection<ValidationFailure> failures, RejectExpenseReportCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000);
        if (command.Reason.Value is { Length: > 0 and < 3 })
        {
            ContractRules.Add(failures, "reason", "The reason field must be at least 3 characters.");
        }
    }

    /// <summary>Checks the file of a receipt.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="file">The upload.</param>
    public static void Receipt(ICollection<ValidationFailure> failures, ReceiptUpload? file)
    {
        if (file is null)
        {
            ContractRules.Add(failures, "receipt", "The receipt field is required.");
        }
        else if (file.Content.Length > ReceiptRules.MaxKilobytes * 1024)
        {
            ContractRules.Add(failures, "receipt", "The receipt field must not be greater than 10240 kilobytes.");
        }
        else if (ReceiptRules.ContentTypeOf(file) is null)
        {
            ContractRules.Add(failures, "receipt", "The receipt field must be a file of type: jpg, jpeg, png, webp, pdf.");
        }
    }

    /// <summary>Prices a line: a mileage line is kilometres times the rate, any other line states its amount.</summary>
    /// <param name="line">The line.</param>
    /// <param name="reportCurrency">The currency of the report.</param>
    /// <param name="field">The field of the amount, for failures.</param>
    /// <returns>The price.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The amount or the rate is not positive.</exception>
    public static ExpensePrice Price(ExpenseLineInput line, string reportCurrency, string field)
    {
        ArgumentNullException.ThrowIfNull(line);
        var currency = line.Currency.Value ?? reportCurrency;
        var rate = line.ExchangeRate.Value ?? 1m;
        decimal? km = null;
        decimal? perKm = null;
        decimal amount;
        if (string.Equals(line.CategoryCode.Value, PrjExpenseVocabulary.Mileage, StringComparison.Ordinal))
        {
            km = CostFigures.Amount(line.MileageKm.Value ?? 0m);
            perKm = CostFigures.Unit(line.MileageRate.Value ?? PrjExpenseVocabulary.DefaultMileageRates.GetValueOrDefault(currency));
            amount = CostFigures.Amount(km.Value * perKm.Value);
        }
        else
        {
            amount = CostFigures.Amount(line.Amount.Value ?? 0m);
        }

        if (amount <= 0m || rate <= 0m)
        {
            throw ExpenseErrors.AmountPositive(field);
        }

        var vat = line.VatRate.Value ?? 0m;
        var vatAmount = vat > 0m ? CostFigures.Amount(amount - (amount / (1m + (vat / 100m)))) : 0m;
        return new ExpensePrice(amount, currency, Math.Round(rate, 6, MidpointRounding.AwayFromZero), CostFigures.Amount(vat), vatAmount, km, perKm);
    }

    /// <summary>Adds the lines up in the currency of the report.</summary>
    /// <param name="report">The report.</param>
    /// <param name="items">Its lines.</param>
    public static void Recalculate(PrjExpenseReport report, IEnumerable<PrjExpenseItem> items)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(items);
        var lines = items.Select(item => (item.IsBillable, item.IsReimbursable, Value: item.Amount * item.ExchangeRate)).ToList();
        report.TotalAmount = CostFigures.Amount(lines.Sum(line => line.Value));
        report.BillableAmount = CostFigures.Amount(lines.Where(line => line.IsBillable).Sum(line => line.Value));
        report.ReimbursableAmount = CostFigures.Amount(lines.Where(line => line.IsReimbursable).Sum(line => line.Value));
    }

    private static void CheckLine(ICollection<ValidationFailure> failures, string at, ExpenseLineInput input, string reportCurrency)
    {
        var mileage = string.Equals(input.CategoryCode.Value, PrjExpenseVocabulary.Mileage, StringComparison.Ordinal);
        _ = ContractRules.Filled(failures, at + "expense_date", input.ExpenseDate, Presence.Required);
        _ = ContractRules.Filled(failures, at + "project_id", input.ProjectId, Presence.Required);
        ContractRules.OneOf(failures, at + "category_code", input.CategoryCode, Presence.Required, PrjExpenseVocabulary.Categories);
        ContractRules.Text(failures, at + "description", input.Description, Presence.Required, 500);
        ContractRules.Amount(failures, at + "amount", input.Amount, mileage ? Presence.Optional : Presence.Required, 0m, 9_999_999_999m, minExclusive: true);
        ContractRules.OneOf(failures, at + "currency", input.Currency, Presence.Optional, PrjExpenseVocabulary.Currencies);
        var differs = input.Currency.Value is { } currency && !string.Equals(currency, reportCurrency, StringComparison.Ordinal);
        ContractRules.Amount(failures, at + "exchange_rate", input.ExchangeRate, differs ? Presence.Required : Presence.Optional, 0m, 99_999m, minExclusive: true);
        ContractRules.Amount(failures, at + "vat_rate", input.VatRate, Presence.Optional, 0m, 100m);
        ContractRules.Amount(failures, at + "mileage_km", input.MileageKm, mileage ? Presence.Required : Presence.Optional, 0m, 100_000m, minExclusive: true);
        ContractRules.Amount(failures, at + "mileage_rate", input.MileageRate, Presence.Optional, 0m, 1_000m, minExclusive: true);
    }
}
