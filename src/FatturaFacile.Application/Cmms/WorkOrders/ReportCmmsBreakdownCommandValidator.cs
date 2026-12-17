// <copyright file="ReportCmmsBreakdownCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="ReportCmmsBreakdownCommand"/>.</summary>
public sealed class ReportCmmsBreakdownCommandValidator : AbstractValidator<ReportCmmsBreakdownCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReportCmmsBreakdownCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public ReportCmmsBreakdownCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            CmmsWorkOrderRules.Check(failures, command, Presence.Required);
            if (command.FailedAt.Value is { } failed && failed > clock.UtcNow)
            {
                ContractRules.Add(failures, "failed_at", "The failed at field must be a date before or equal to now.");
            }
        });
    }
}
