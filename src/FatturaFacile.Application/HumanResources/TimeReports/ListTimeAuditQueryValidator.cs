// <copyright file="ListTimeAuditQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Validates <see cref="ListTimeAuditQuery"/>.</summary>
public sealed class ListTimeAuditQueryValidator : AbstractValidator<ListTimeAuditQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTimeAuditQueryValidator"/> class.</summary>
    public ListTimeAuditQueryValidator()
    {
        this.Check<ListTimeAuditQuery>((query, failures) =>
        {
            if (query.From is { } from && query.To is { } to && to < from)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }
}
