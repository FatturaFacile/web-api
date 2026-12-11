// <copyright file="GiveRegisterContractNoticeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FluentValidation;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Validates <see cref="GiveRegisterContractNoticeCommand"/>: the day cannot be in the future.
/// </summary>
public sealed class GiveRegisterContractNoticeCommandValidator : AbstractValidator<GiveRegisterContractNoticeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GiveRegisterContractNoticeCommandValidator"/> class.
    /// </summary>
    /// <param name="calendar">The calendar of the active company.</param>
    public GiveRegisterContractNoticeCommandValidator(ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.NoticeGivenAt.Value is { } day && day > await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "notice_given_at", "The notice given at field must be a date before or equal to today.");
            }
        });
    }
}
