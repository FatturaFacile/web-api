// <copyright file="ListSddCandidatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The rules of the candidate list.</summary>
public sealed class ListSddCandidatesQueryValidator : AbstractValidator<ListSddCandidatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSddCandidatesQueryValidator"/> class.</summary>
    public ListSddCandidatesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!DateOnly.TryParseExact(query.CollectionDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                ContractRules.Add(failures, "collection_date", "The collection date field must be a valid date.");
            }

            if (query.Scheme is null || !SddSchemes.All.Contains(query.Scheme, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "scheme", "The selected scheme is invalid.");
            }

            if (!string.IsNullOrWhiteSpace(query.CustomerId) && !Guid.TryParse(query.CustomerId, out _))
            {
                ContractRules.Add(failures, "customer_id", "The customer id field must be a valid UUID.");
            }
        });
    }
}
