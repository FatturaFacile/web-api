// <copyright file="RunChildcareBillingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>
/// Handles <see cref="RunChildcareBillingCommand"/>. Each child is billed in its own transaction, so that one that cannot be billed
/// safely does not stop the others.
/// </summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="biller">The biller of one child.</param>
public sealed class RunChildcareBillingCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    ChildcareMonthlyBiller biller)
    : IRequestHandler<RunChildcareBillingCommand, ChildcareBillingRunDto>
{
    /// <inheritdoc/>
    public Task<ChildcareBillingRunDto> Handle(RunChildcareBillingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareBillingRunDto> HandleCoreAsync(RunChildcareBillingCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireBillingAsync(cancellationToken).ConfigureAwait(false);
        _ = ChildcareClock.TryParseMonth(request.Period, out var start);
        var end = start.AddMonths(1).AddDays(-1);
        var enrolled = await children
            .ListAsync(c => c.EnrolledOn <= end && (c.LeftOn == null || c.LeftOn >= start), cancellationToken)
            .ConfigureAwait(false);
        List<ChildcareBilledChildDto> billed = [];
        List<ChildcareSkippedChildDto> skipped = [];
        foreach (var child in enrolled.OrderBy(c => c.ReferenceCode, StringComparer.Ordinal))
        {
            try
            {
                var bill = await biller.BillAsync(child, request.Period!, start, request.Date!.Value, cancellationToken).ConfigureAwait(false);
                if (bill is not null)
                {
                    billed.Add(new ChildcareBilledChildDto(child.Id, child.ReferenceCode, bill.NetAmount, bill.InvoiceId));
                }
            }
            catch (BusinessRuleViolationException exception)
            {
                skipped.Add(new ChildcareSkippedChildDto(child.Id, child.ReferenceCode, exception.Message));
            }
        }

        return new ChildcareBillingRunDto(request.Period!, billed, skipped);
    }
}
