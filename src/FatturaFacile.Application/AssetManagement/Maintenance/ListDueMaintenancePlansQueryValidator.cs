// <copyright file="ListDueMaintenancePlansQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="ListDueMaintenancePlansQuery"/>.</summary>
public sealed class ListDueMaintenancePlansQueryValidator : AbstractValidator<ListDueMaintenancePlansQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDueMaintenancePlansQueryValidator"/> class.</summary>
    public ListDueMaintenancePlansQueryValidator()
    {
            this.Check((query, failures) =>
            {
                if (!string.IsNullOrWhiteSpace(query.AsOf) && !DateOnly.TryParse(query.AsOf, CultureInfo.InvariantCulture, out _))
                {
                    ContractRules.Add(failures, "as_of", "The as of field must be a valid date.");
                }
            });
    }
}
