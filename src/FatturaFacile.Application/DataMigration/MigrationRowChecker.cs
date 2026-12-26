// <copyright file="MigrationRowChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Mail;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Maps one row and checks everything that does not need the database.</summary>
public static class MigrationRowChecker
{
    private const decimal InvoiceTolerance = 0.05m;

    private static readonly string[] Currencies =
        ["CHF", "EUR", "USD", "GBP", "JPY", "CNY", "SEK", "NOK", "DKK", "PLN", "CZK", "HUF", "CAD", "AUD", "NZD", "RON", "BGN", "TRY", "INR", "BRL", "ZAR", "SGD", "HKD", "AED"];

    /// <summary>Checks a row.</summary>
    /// <param name="entity">The target entity.</param>
    /// <param name="raw">The values of the file.</param>
    /// <param name="mappings">The column mapping of the entity; empty to read the fields by name.</param>
    /// <param name="transformations">The formats of the file.</param>
    /// <returns>The mapped values and the problems.</returns>
    public static MigrationRowResult Check(
        string entity,
        IReadOnlyDictionary<string, string> raw,
        IReadOnlyDictionary<string, MigrationColumnMapping> mappings,
        MigrationTransformations transformations)
    {
        ArgumentNullException.ThrowIfNull(raw);
        ArgumentNullException.ThrowIfNull(mappings);
        ArgumentNullException.ThrowIfNull(transformations);
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        var issues = new List<MigrationIssue>();
        var fields = MigrationSchema.Of(entity);
        foreach (var field in fields)
        {
            var mapping = mappings.GetValueOrDefault(field.Field);
            var column = mapping?.SourceColumn;
            var value = (column is { Length: > 0 } && raw.TryGetValue(column, out var mapped) ? mapped : raw.GetValueOrDefault(field.Field))?.Trim() ?? string.Empty;
            value = value.Length == 0 ? mapping?.DefaultValue?.Trim() ?? string.Empty : value;
            // An opening line without currency is in the base currency of the books, which needs no exchange rate.
            if (value.Length == 0 && field.Type == MigrationFieldType.Currency && !string.Equals(entity, MigrationEntities.OpeningGlBalances, StringComparison.Ordinal))
            {
                value = transformations.CurrencyDefault;
            }

            values[field.Field] = value;
        }

        foreach (var field in fields)
        {
            var value = values[field.Field];
            if (value.Length == 0)
            {
                if (field.Required)
                {
                    issues.Add(new MigrationIssue(field.Field, value, "MISSING_REQUIRED_FIELD", field.Sample.Length > 0 ? field.Sample : null));
                }

                continue;
            }

            CheckValue(field, values, transformations, issues);
        }

        CheckRow(entity, values, issues);
        return new MigrationRowResult(values, issues);
    }

    private static string Amount(decimal value) => value.ToString("0.00##", CultureInfo.InvariantCulture);

    private static void CheckNumber(MigrationSchemaField field, Dictionary<string, string> values, MigrationTransformations transformations, List<MigrationIssue> issues)
    {
        var value = values[field.Field];
        var number = MigrationValues.ParseAmount(value, transformations);
        var max = MigrationValues.MaxAmount;
        if (field.Type == MigrationFieldType.Rate)
        {
            max = 100m;
        }
        else if (field.Type == MigrationFieldType.Days)
        {
            max = 3650m;
        }

        var fraction = field.Type == MigrationFieldType.Days && number % 1m != 0m;
        if (number is { } parsed && parsed >= 0m && parsed <= max && !fraction)
        {
            values[field.Field] = field.Type == MigrationFieldType.Days ? parsed.ToString("0", CultureInfo.InvariantCulture) : Amount(parsed);
        }
        else
        {
            issues.Add(new MigrationIssue(field.Field, value, "INVALID_NUMBER"));
        }
    }

    private static void CheckRow(string entity, Dictionary<string, string> values, List<MigrationIssue> issues)
    {
        if (issues.Count > 0)
        {
            return;
        }

        decimal Read(string field) => decimal.TryParse(values.GetValueOrDefault(field), NumberStyles.Number, CultureInfo.InvariantCulture, out var n) ? n : 0m;
        if (string.Equals(entity, MigrationEntities.OpeningGlBalances, StringComparison.Ordinal))
        {
            if ((Read("debit_amount") > 0m) == (Read("credit_amount") > 0m))
            {
                issues.Add(new MigrationIssue("debit_amount", values["debit_amount"], "INVALID_VALUE"));
            }
        }
        else if (string.Equals(entity, MigrationEntities.OpenArApItems, StringComparison.Ordinal))
        {
            if (Read("original_amount") <= 0m || Read("open_amount") <= 0m)
            {
                issues.Add(new MigrationIssue("open_amount", values["open_amount"], "INVALID_VALUE"));
            }
            else if (Read("open_amount") > Read("original_amount"))
            {
                issues.Add(new MigrationIssue("open_amount", values["open_amount"], "OPEN_AMOUNT_EXCEEDS_ORIGINAL", values["original_amount"]));
            }
        }
        else if (string.Equals(entity, MigrationEntities.HistoricalInvoices, StringComparison.Ordinal))
        {
            var expected = Read("total_net") + Read("total_tax");
            if (Math.Abs(Read("total_gross") - expected) > InvoiceTolerance)
            {
                issues.Add(new MigrationIssue("total_gross", values["total_gross"], "INVOICE_TOTAL_MISMATCH", Amount(expected)));
            }
            else if (Read("total_tax") > Read("total_net"))
            {
                issues.Add(new MigrationIssue("total_tax", values["total_tax"], "INVALID_VALUE"));
            }
        }
    }

    private static void CheckValue(MigrationSchemaField field, Dictionary<string, string> values, MigrationTransformations transformations, List<MigrationIssue> issues)
    {
        var value = values[field.Field];
        void Reject(string code, string? fix = null) => issues.Add(new MigrationIssue(field.Field, value, code, fix));
        if (field.Type is MigrationFieldType.Amount or MigrationFieldType.Rate or MigrationFieldType.Days)
        {
            CheckNumber(field, values, transformations, issues);
            return;
        }

        if (field.Type == MigrationFieldType.Date)
        {
            if (MigrationValues.ParseDate(value, transformations.DateFormat) is { } date)
            {
                values[field.Field] = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            else
            {
                Reject("INVALID_DATE");
            }

            return;
        }

        if (value.Length > field.MaxLength && field.Type is MigrationFieldType.Text or MigrationFieldType.Email)
        {
            Reject("VALUE_TOO_LONG", value[..field.MaxLength]);
            return;
        }

        if (field.Type is MigrationFieldType.Choice or MigrationFieldType.Country or MigrationFieldType.Currency or MigrationFieldType.Email)
        {
            CheckText(field, values, transformations, issues);
        }
        else if (field.Type != MigrationFieldType.Text)
        {
            CheckIdentifier(field, values, issues);
        }
    }

    private static void CheckText(MigrationSchemaField field, Dictionary<string, string> values, MigrationTransformations transformations, List<MigrationIssue> issues)
    {
        var value = values[field.Field];
        void Reject(string code, string? fix = null) => issues.Add(new MigrationIssue(field.Field, value, code, fix));
        if (field.Type == MigrationFieldType.Choice)
        {
            if (field.Accepted.FirstOrDefault(a => string.Equals(a, value, StringComparison.OrdinalIgnoreCase)) is { } accepted)
            {
                values[field.Field] = accepted;
            }
            else
            {
                Reject("INVALID_VALUE", field.Accepted[0]);
            }
        }
        else if (field.Type == MigrationFieldType.Country)
        {
            if (value.Length == 2 && value.All(char.IsAsciiLetter))
            {
                values[field.Field] = value.ToUpperInvariant();
            }
            else
            {
                Reject("INVALID_VALUE");
            }
        }
        else if (field.Type == MigrationFieldType.Currency)
        {
            if (Currencies.Contains(value, StringComparer.OrdinalIgnoreCase))
            {
                values[field.Field] = value.ToUpperInvariant();
            }
            else
            {
                Reject("UNKNOWN_CURRENCY_CODE", transformations.CurrencyDefault);
            }
        }
        else if (!MailAddress.TryCreate(value, out var address) || !string.Equals(address.Address, value, StringComparison.Ordinal))
        {
            Reject("INVALID_VALUE");
        }
    }

    private static void CheckIdentifier(MigrationSchemaField field, Dictionary<string, string> values, List<MigrationIssue> issues)
    {
        var value = values[field.Field];
        var identifier = Contact.NormalizeIdentifier(value) ?? string.Empty;
        string? code = null;
        string? fix = null;
        var normalized = identifier;
        if (field.Type == MigrationFieldType.ItalianVat)
        {
            // Foreign VAT numbers are only length checked.
            var italian = string.Equals(values.GetValueOrDefault("country"), "IT", StringComparison.OrdinalIgnoreCase);
            if (identifier.Length > field.MaxLength || (italian && !Domain.Crm.FiscalIdentifiers.IsValidItalianVat(identifier)))
            {
                code = "INVALID_ITALIAN_VAT";
            }
        }
        else if (field.Type == MigrationFieldType.ItalianFiscalCode)
        {
            if (identifier.Length > field.MaxLength || !FiscalIdentity.IsValidItalianFiscalCode(identifier))
            {
                (code, fix) = ("INVALID_ITALIAN_FISCAL_CODE", identifier);
            }
        }
        else if (field.Type == MigrationFieldType.SwissUid)
        {
            if (!Domain.Crm.FiscalIdentifiers.IsValidSwissUid(identifier))
            {
                code = "INVALID_SWISS_UID";
            }
        }
        else if (field.Type == MigrationFieldType.Iban)
        {
            normalized = IbanChecks.Normalize(value);
            code = IbanChecks.IsChecksumValid(value) ? null : "INVALID_IBAN_CHECKSUM";
        }
        else
        {
            normalized = IbanChecks.Normalize(value);
            code = IbanChecks.IsValidQrIban(value) ? null : "INVALID_SWISS_QR_IBAN";
        }

        if (code is null)
        {
            values[field.Field] = normalized;
        }
        else
        {
            issues.Add(new MigrationIssue(field.Field, value, code, fix));
        }
    }
}
