// <copyright file="ListInflationIndicesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Validates <see cref="ListInflationIndicesQuery"/>: the index, when given, must be a known one.
/// </summary>
public sealed class ListInflationIndicesQueryValidator : AbstractValidator<ListInflationIndicesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListInflationIndicesQueryValidator"/> class.
    /// </summary>
    public ListInflationIndicesQueryValidator()
    {
        this.Check((query, failures) => ContractRules.OneOf(failures, "index_type", new Optional<string?>(query.IndexType), Presence.Optional, InflationIndexTypes.All));
    }
}
