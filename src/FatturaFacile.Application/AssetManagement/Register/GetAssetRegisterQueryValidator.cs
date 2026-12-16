// <copyright file="GetAssetRegisterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>Validates <see cref="GetAssetRegisterQuery"/> (Laravel "AssetRegisterRequest").</summary>
public sealed class GetAssetRegisterQueryValidator : AbstractValidator<GetAssetRegisterQuery>
{
    private static readonly string[] Formats = ["json", "csv", "pdf"];
    private static readonly string[] Jurisdictions = ["CH", "IT"];
    private static readonly string[] Locales = ["it", "en", "de", "fr", "it-CH", "de-CH", "fr-CH", "it-IT"];

    /// <summary>Initializes a new instance of the <see cref="GetAssetRegisterQueryValidator"/> class.</summary>
    public GetAssetRegisterQueryValidator()
    {
            this.Check((query, failures) =>
            {
                if (string.IsNullOrWhiteSpace(query.Year))
                {
                    ContractRules.Add(failures, "year", "The year field is required.");
                }
                else if (!InRange(query.Year, 1900, 2200))
                {
                    ContractRules.Add(failures, "year", "The year field must be between 1900 and 2200.");
                }

                if (!string.IsNullOrEmpty(query.PerPage) && !InRange(query.PerPage, 1, 200))
                {
                    ContractRules.Add(failures, "per_page", "The per page field must be between 1 and 200.");
                }

                OneOf(failures, "ledger_type", query.LedgerType, AssetLedgers.Accepted);
                OneOf(failures, "format", query.Format, Formats);
                OneOf(failures, "jurisdiction", query.Jurisdiction, Jurisdictions);
                OneOf(failures, "locale", query.Locale, Locales);
            });
    }

    private static bool InRange(string value, int min, int max) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number >= min && number <= max;

    private static void OneOf(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (!string.IsNullOrEmpty(value) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
