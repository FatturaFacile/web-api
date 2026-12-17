// <copyright file="ListDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Validates the filters.</summary>
public sealed class ListDocumentsQueryValidator : AbstractValidator<ListDocumentsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDocumentsQueryValidator"/> class.</summary>
    public ListDocumentsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.Uuid(failures, "mfg_item_id", query.MfgItemId);
            QueryRules.Uuid(failures, "revision_id", query.RevisionId);
            if (!string.IsNullOrEmpty(query.Category))
            {
                ContractRules.OneOf(failures, "category", new Optional<string?>(query.Category), Presence.Optional, PlmVocabulary.DocumentCategories);
            }

            if (!string.IsNullOrEmpty(query.Status))
            {
                ContractRules.OneOf(failures, "status", new Optional<string?>(query.Status), Presence.Optional, PlmVocabulary.DocumentStatuses);
            }

            ContractRules.Text(failures, "search", new Optional<string?>(query.Search), Presence.Optional, 100);
        });
    }
}
