// <copyright file="RunLeasePostingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Sales.Documents;
using FluentValidation;

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>Validates <see cref="RunLeasePostingsCommand"/>.</summary>
public sealed class RunLeasePostingsCommandValidator : AbstractValidator<RunLeasePostingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RunLeasePostingsCommandValidator"/> class.</summary>
    /// <param name="calendar">The calendar of the company.</param>
    public RunLeasePostingsCommandValidator(ITenantCalendar calendar)
    {
        this.CheckLookups((command, failures, cancellationToken) => ThroughDateRules.CheckAsync(failures, command.ThroughDate, calendar, cancellationToken));
    }
}
