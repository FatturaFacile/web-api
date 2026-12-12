// <copyright file="CreatePaymentFlowBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Validates <see cref="CreatePaymentFlowBatchCommand"/>.</summary>
public sealed class CreatePaymentFlowBatchCommandValidator : AbstractValidator<CreatePaymentFlowBatchCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePaymentFlowBatchCommandValidator"/> class.</summary>
    /// <param name="calendar">The calendar of the tenant.</param>
    public CreatePaymentFlowBatchCommandValidator(ITenantCalendar calendar)
    {
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<FluentValidation.Results.ValidationFailure>();
            PaymentFlowRequestRules.Check(command, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false), failures);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
