// <copyright file="SaveCpqQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Mail;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quoting;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Validates <see cref="SaveCpqQuoteCommand"/> (Laravel "SaveQuoteRequest"): the header, the sections and the lines, with the
/// errors keyed like "lines.0.unit_price".
/// </summary>
public sealed class SaveCpqQuoteCommandValidator : AbstractValidator<SaveCpqQuoteCommand>
{
    private static readonly string[] Jurisdictions = ["CH", "IT", "EU"];

    private static readonly string[] Locales = ["it-CH", "de-CH", "fr-CH", "it-IT", "en"];

    private static readonly string[] Currencies = ["CHF", "EUR"];

    private readonly IDateTimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveCpqQuoteCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public SaveCpqQuoteCommandValidator(IDateTimeProvider clock)
    {
        _clock = clock;
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            CheckHeader(failures, command);
            CheckSections(failures, command);
            CheckLines(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void CheckFlag(List<ValidationFailure> failures, string field, Optional<bool?> value)
    {
        if (value.HasValue && value.Value is null)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be true or false.");
        }
    }

    private static void CheckEmail(List<ValidationFailure> failures, Optional<string?> value)
    {
        ContractRules.Text(failures, "customer_email", value, Presence.Optional, 190);
        if (value.Value is { Length: > 0 } email && !(email.Contains('@', StringComparison.Ordinal) && MailAddress.TryCreate(email, out var parsed) && string.Equals(parsed.Address, email, StringComparison.Ordinal)))
        {
            ContractRules.Add(failures, "customer_email", "The customer email field must be a valid email address.");
        }
    }

    private static void CheckSections(List<ValidationFailure> failures, SaveCpqQuoteCommand command)
    {
        if (!command.Sections.HasValue)
        {
            return;
        }

        if (command.Sections.Value is not { } sections)
        {
            ContractRules.Add(failures, "sections", "The sections field must be an array.");
            return;
        }

        if (sections.Count > 100)
        {
            ContractRules.Add(failures, "sections", "The sections field must not have more than 100 items.");
        }

        for (var index = 0; index < sections.Count; index++)
        {
            var prefix = "sections." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var section = sections[index];
            ContractRules.Text(failures, prefix + "key", section.Key, Presence.Required, 64);
            ContractRules.Text(failures, prefix + "title", section.Title, Presence.Required, 190);
            ContractRules.Text(failures, prefix + "description", section.Description, Presence.Optional, 5000);
            CheckFlag(failures, prefix + "page_break_before", section.PageBreakBefore);
            ContractRules.Amount(failures, prefix + "discount_percent", section.DiscountPercent, Presence.RequiredWhenSent, 0m, 100m);
        }
    }

    private static void CheckTiers(List<ValidationFailure> failures, string prefix, CpqLineInput line)
    {
        if (!line.TierPrices.HasValue || line.TierPrices.Value is not { } tiers)
        {
            return;
        }

        for (var index = 0; index < tiers.Count; index++)
        {
            var tier = prefix + "tier_prices." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ContractRules.Amount(failures, tier + "min_qty", tiers[index].MinQty, Presence.Required, 0m, max: null);
            ContractRules.Amount(failures, tier + "unit_price", tiers[index].UnitPrice, Presence.Required, 0m, max: null);
        }
    }

    private static void CheckLine(List<ValidationFailure> failures, string prefix, CpqLineInput line)
    {
        ContractRules.Text(failures, prefix + "section_key", line.SectionKey, Presence.Optional, 64);
        ContractRules.OneOf(failures, prefix + "line_type", line.LineType, Presence.Required, CpqLineTypes.All);
        ContractRules.OneOf(failures, prefix + "selection_mode", line.SelectionMode, Presence.RequiredWhenSent, CpqSelectionModes.All);
        var grouped = string.Equals(line.SelectionMode.Value, CpqSelectionModes.AlternativeGroup, StringComparison.Ordinal);
        ContractRules.Text(failures, prefix + "alternative_group", line.AlternativeGroup, grouped ? Presence.Required : Presence.Optional, 64);
        CheckFlag(failures, prefix + "is_default_selected", line.IsDefaultSelected);
        ContractRules.Text(failures, prefix + "sku", line.Sku, Presence.Optional, 64);
        ContractRules.Text(failures, prefix + "description", line.Description, Presence.Required, 500);
        ContractRules.Text(failures, prefix + "long_description", line.LongDescription, Presence.Optional, 5000);
        ContractRules.Text(failures, prefix + "uom", line.Uom, Presence.Optional, 16);
        ContractRules.Text(failures, prefix + "resource_role", line.ResourceRole, Presence.Optional, 120);
        ContractRules.Amount(failures, prefix + "quantity", line.Quantity, Presence.RequiredWhenSent, 0m, max: null);
        ContractRules.Amount(failures, prefix + "unit_price", line.UnitPrice, Presence.RequiredWhenSent, 0m, max: null);
        ContractRules.Amount(failures, prefix + "unit_cost", line.UnitCost, Presence.RequiredWhenSent, 0m, max: null);
        ContractRules.Amount(failures, prefix + "discount_percent", line.DiscountPercent, Presence.RequiredWhenSent, 0m, 100m);
        ContractRules.Amount(failures, prefix + "discount_fixed", line.DiscountFixed, Presence.RequiredWhenSent, 0m, max: null);
        ContractRules.Amount(failures, prefix + "tax_rate", line.TaxRate, Presence.RequiredWhenSent, 0m, 100m);
        CheckTiers(failures, prefix, line);
    }

    private static void CheckLines(List<ValidationFailure> failures, SaveCpqQuoteCommand command)
    {
        if (!command.Lines.HasValue)
        {
            return;
        }

        if (command.Lines.Value is not { } lines)
        {
            ContractRules.Add(failures, "lines", "The lines field must be an array.");
            return;
        }

        if (lines.Count > 1000)
        {
            ContractRules.Add(failures, "lines", "The lines field must not have more than 1000 items.");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            CheckLine(failures, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".", lines[index]);
        }
    }

    private void CheckHeader(List<ValidationFailure> failures, SaveCpqQuoteCommand command)
    {
        ContractRules.OneOf(failures, "jurisdiction", command.Jurisdiction, Presence.RequiredWhenSent, Jurisdictions);
        ContractRules.OneOf(failures, "locale", command.Locale, Presence.RequiredWhenSent, Locales);
        ContractRules.Text(failures, "customer_name", command.CustomerName, command.Id is null ? Presence.Required : Presence.RequiredWhenSent, 190);
        CheckEmail(failures, command.CustomerEmail);
        ContractRules.Text(failures, "customer_phone", command.CustomerPhone, Presence.Optional, 40);
        ContractRules.OneOf(failures, "currency", command.Currency, Presence.RequiredWhenSent, Currencies);
        ContractRules.Amount(failures, "exchange_rate", command.ExchangeRate, Presence.RequiredWhenSent, 0m, max: null, minExclusive: true);
        CheckValidUntil(failures, command.ValidUntil);
        ContractRules.Text(failures, "payment_terms", command.PaymentTerms, Presence.Optional, 120);
        ContractRules.Text(failures, "incoterms", command.Incoterms, Presence.Optional, 12);
        ContractRules.Text(failures, "cover_letter", command.CoverLetter, Presence.Optional, 20000);
        ContractRules.Text(failures, "terms_and_conditions", command.TermsAndConditions, Presence.Optional, 50000);
        ContractRules.Amount(failures, "header_discount_percent", command.HeaderDiscountPercent, Presence.RequiredWhenSent, 0m, 100m);
        ContractRules.Amount(failures, "min_margin_percent", command.MinMarginPercent, Presence.Optional, -100m, 100m);
        CheckFlag(failures, "auto_convert", command.AutoConvert);
        ContractRules.OneOf(failures, "auto_convert_target", command.AutoConvertTarget, Presence.Optional, CpqConversionTargets.All);
        ContractRules.OneOf(failures, "signature_level", command.SignatureLevel, Presence.RequiredWhenSent, CpqSignatureLevels.All);
    }

    private void CheckValidUntil(List<ValidationFailure> failures, Optional<DateOnly?> validUntil)
    {
        if (validUntil.Value is { } day && day < DateOnly.FromDateTime(_clock.UtcNow))
        {
            ContractRules.Add(failures, "valid_until", "The valid until field must be a date after or equal to today.");
        }
    }
}
