// <copyright file="CheckReturnEligibilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Handles <see cref="CheckReturnEligibilityQuery"/> (Laravel "CustomerReturnController::eligibilityCheck").
/// </summary>
/// <param name="evaluator">The eligibility evaluator.</param>
public sealed class CheckReturnEligibilityQueryHandler(ReturnEligibilityEvaluator evaluator) : IRequestHandler<CheckReturnEligibilityQuery, ReturnEligibilityDto>
{
    /// <inheritdoc/>
    public Task<ReturnEligibilityDto> Handle(CheckReturnEligibilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return evaluator.EvaluateAsync(
            new ReturnEvaluationRequest(
                request.ContactId.Value!.Value,
                request.InvoiceId.Value,
                request.DeliveryNoteId.Value,
                request.ReasonCode.Value!,
                request.RequestedOn.Value,
                request.RestockingFeePercent.Value,
                [.. request.Lines.Value!.Select(l => l.ToRequest())]),
            cancellationToken);
    }
}
