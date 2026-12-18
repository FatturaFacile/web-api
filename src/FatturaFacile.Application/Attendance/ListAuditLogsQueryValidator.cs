// <copyright file="ListAuditLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="ListAuditLogsQuery"/>.</summary>
public sealed class ListAuditLogsQueryValidator : AbstractValidator<ListAuditLogsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListAuditLogsQueryValidator"/> class.</summary>
    public ListAuditLogsQueryValidator()
    {
        this.Check<ListAuditLogsQuery>((query, failures) =>
        {
            if (query.Action is { } action && !AttAuditActions.All.Contains(action, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "action", "The selected action is invalid.");
            }

            if (query.From is { } from && query.To is { } to && to < from)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }
}
