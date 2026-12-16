// <copyright file="ListProposalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>Validates <see cref="ListProposalsQuery"/>.</summary>
public sealed class ListProposalsQueryValidator : AbstractValidator<ListProposalsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListProposalsQueryValidator"/> class.</summary>
    public ListProposalsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            DebtFilterRules.Day(failures, "as_of", query.AsOf);
            ContractRules.OneOf(failures, "jurisdiction", query.Jurisdiction, Presence.Optional, DebtJurisdictions.All);
            ClmValidation.ExactLength(failures, "currency", query.Currency, Presence.Optional, 3);
            DebtFilterRules.Uuid(failures, "customer_id", query.CustomerId);
            DebtFilterRules.Whole(failures, "level", query.Level, 0, 3);
            DebtFilterRules.Flag(failures, "include_excluded", query.IncludeExcluded);
            ContractRules.Text(failures, "search", query.Search, Presence.Optional, 100);
        });
    }
}
