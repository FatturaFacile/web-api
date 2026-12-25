// <copyright file="GetReportDefinitionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Returns a saved report the caller may read.</summary>
/// <param name="access">Who may see what.</param>
public sealed class GetReportDefinitionQueryHandler(ReportDefinitionAccess access) : IRequestHandler<GetReportDefinitionQuery, ReportDefinitionDto>
{
    /// <inheritdoc/>
    public Task<ReportDefinitionDto> Handle(GetReportDefinitionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ReportDefinitionDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken) =>
        access.Map(await access.VisibleAsync(id, cancellationToken).ConfigureAwait(false));
}
