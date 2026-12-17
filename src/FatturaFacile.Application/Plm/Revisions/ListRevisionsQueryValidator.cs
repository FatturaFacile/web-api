// <copyright file="ListRevisionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Validates the filters.</summary>
public sealed class ListRevisionsQueryValidator : AbstractValidator<ListRevisionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRevisionsQueryValidator"/> class.</summary>
    public ListRevisionsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.Uuid(failures, "mfg_item_id", query.MfgItemId);
            if (!string.IsNullOrEmpty(query.Status))
            {
                ContractRules.OneOf(failures, "status", new Optional<string?>(query.Status), Presence.Optional, PlmVocabulary.RevisionStatuses);
            }
        });
    }
}
