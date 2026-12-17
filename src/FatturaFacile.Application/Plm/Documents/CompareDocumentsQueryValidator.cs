// <copyright file="CompareDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Validates the two revisions.</summary>
public sealed class CompareDocumentsQueryValidator : AbstractValidator<CompareDocumentsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CompareDocumentsQueryValidator"/> class.</summary>
    public CompareDocumentsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            foreach (var (field, value) in new[] { ("from_revision_id", query.FromRevisionId), ("to_revision_id", query.ToRevisionId) })
            {
                if (string.IsNullOrEmpty(value))
                {
                    ContractRules.Add(failures, field, $"The {field.Replace('_', ' ')} field is required.");
                }
                else
                {
                    QueryRules.Uuid(failures, field, value);
                }
            }
        });
    }
}
