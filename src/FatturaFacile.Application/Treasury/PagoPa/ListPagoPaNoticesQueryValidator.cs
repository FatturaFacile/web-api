// <copyright file="ListPagoPaNoticesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Validates <see cref="ListPagoPaNoticesQuery"/>: the status, when sent, is one of the four statuses.
/// </summary>
public sealed class ListPagoPaNoticesQueryValidator : AbstractValidator<ListPagoPaNoticesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListPagoPaNoticesQueryValidator"/> class.
    /// </summary>
    public ListPagoPaNoticesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Status) && !PagoPaNoticeStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }
        });
    }
}
