// <copyright file="GetInspectionPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Handles <see cref="GetInspectionPlanQuery"/>.</summary>
/// <param name="book">The plan book.</param>
public sealed class GetInspectionPlanQueryHandler(InspectionPlanBook book) : IRequestHandler<GetInspectionPlanQuery, InspectionPlanDto>
{
    /// <inheritdoc/>
    public Task<InspectionPlanDto> Handle(GetInspectionPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionPlanDto> HandleCoreAsync(GetInspectionPlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
