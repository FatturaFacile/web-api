// <copyright file="GetDssReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="GetDssReconciliationQuery"/>.</summary>
/// <param name="reconciler">The reconciler.</param>
public sealed class GetDssReconciliationQueryHandler(DssReconciler reconciler) : IRequestHandler<GetDssReconciliationQuery, DssReconciliationDto>
{
    /// <inheritdoc/>
    public Task<DssReconciliationDto> Handle(GetDssReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reconciler.ReconcileAsync(cancellationToken);
    }
}
