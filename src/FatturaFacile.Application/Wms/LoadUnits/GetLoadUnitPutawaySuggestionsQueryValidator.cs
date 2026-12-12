// <copyright file="GetLoadUnitPutawaySuggestionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates <see cref="GetLoadUnitPutawaySuggestionsQuery"/>.
/// </summary>
public sealed class GetLoadUnitPutawaySuggestionsQueryValidator : AbstractValidator<GetLoadUnitPutawaySuggestionsQuery>
{
    /// <summary>The most bins that can be asked for.</summary>
    public const int MaxLimit = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetLoadUnitPutawaySuggestionsQueryValidator"/> class.
    /// </summary>
    public GetLoadUnitPutawaySuggestionsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (query.Limit is { } text && (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var limit) || limit < 1 || limit > MaxLimit))
            {
                ContractRules.Add(failures, "limit", "The limit field must be between 1 and 20.");
            }
        });
    }
}
