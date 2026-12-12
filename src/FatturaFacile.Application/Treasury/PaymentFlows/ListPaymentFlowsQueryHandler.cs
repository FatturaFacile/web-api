// <copyright file="ListPaymentFlowsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Handles <see cref="ListPaymentFlowsQuery"/>.</summary>
public sealed class ListPaymentFlowsQueryHandler : IRequestHandler<ListPaymentFlowsQuery, IReadOnlyList<PaymentFlowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PaymentFlowDto>> Handle(ListPaymentFlowsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PaymentFlowDto>>(
            [.. PaymentFlowDefinition.All.Select(f => new PaymentFlowDto(f.Flow, f.PainVersion, f.Currencies, f.RequiresCuc, !f.IsSwiss))]);
}
