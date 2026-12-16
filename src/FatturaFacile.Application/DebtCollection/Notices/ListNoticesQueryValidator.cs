// <copyright file="ListNoticesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Validates <see cref="ListNoticesQuery"/>.</summary>
public sealed class ListNoticesQueryValidator : AbstractValidator<ListNoticesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListNoticesQueryValidator"/> class.</summary>
    public ListNoticesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            DebtFilterRules.Uuid(failures, "customer_id", query.Filters.CustomerId);
            ContractRules.OneOf(failures, "status", query.Filters.Status, Presence.Optional, DebtCollectionLookups.NoticeStatuses);
            DebtFilterRules.Whole(failures, "level", query.Filters.Level, 0, 3);
            ContractRules.OneOf(failures, "kind", query.Filters.Kind, Presence.Optional, DebtCollectionLookups.NoticeKinds);
            DebtFilterRules.Uuid(failures, "batch_id", query.Filters.BatchId);
        });
    }
}
