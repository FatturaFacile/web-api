// <copyright file="ListItemProfilesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Validates the filters of <see cref="ListItemProfilesQuery"/>.
/// </summary>
public sealed class ListItemProfilesQueryValidator : AbstractValidator<ListItemProfilesQuery>
{
    private const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListItemProfilesQueryValidator"/> class.
    /// </summary>
    public ListItemProfilesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WmsRules.BooleanFilter(failures, "missing", query.Missing);
            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }
}
