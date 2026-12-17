// <copyright file="GetInspectionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Handles <see cref="GetInspectionQuery"/>.</summary>
/// <param name="book">The inspection book.</param>
public sealed class GetInspectionQueryHandler(InspectionBook book) : IRequestHandler<GetInspectionQuery, InspectionDto>
{
    /// <inheritdoc/>
    public Task<InspectionDto> Handle(GetInspectionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionDto> HandleCoreAsync(GetInspectionQuery request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(inspection, cancellationToken).ConfigureAwait(false);
    }
}
