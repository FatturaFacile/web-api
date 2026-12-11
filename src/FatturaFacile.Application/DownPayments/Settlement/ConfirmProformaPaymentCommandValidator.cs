// <copyright file="ConfirmProformaPaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Sales.Documents;
using FluentValidation;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Validates <see cref="ConfirmProformaPaymentCommand"/> (Laravel "ConfirmPaymentRequest").
/// </summary>
public sealed class ConfirmProformaPaymentCommandValidator : AbstractValidator<ConfirmProformaPaymentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmProformaPaymentCommandValidator"/> class.
    /// </summary>
    /// <param name="calendar">The calendar of the company.</param>
    public ConfirmProformaPaymentCommandValidator(ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        this.Check((command, failures) => ConfirmPaymentRules.Check(failures, command.PaidAt, command.Reference, command.PaymentMethod, command.PaymentAccount));
        this.CheckLookups(async (command, failures, cancellationToken) =>
            ConfirmPaymentRules.NotInTheFuture(failures, command.PaidAt, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)));
    }
}
