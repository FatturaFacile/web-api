// <copyright file="PivotDesignedReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Pivot;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Builds the matrix of a saved report.</summary>
/// <param name="access">The access rules.</param>
/// <param name="runner">The runner.</param>
public sealed class PivotDesignedReportQueryHandler(DesignedReportAccess access, PivotRunner runner)
    : IRequestHandler<PivotDesignedReportQuery, PivotResultDto>
{
    /// <inheritdoc/>
    public Task<PivotResultDto> Handle(PivotDesignedReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PivotResultDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var report = await access.FindAsync(id, cancellationToken).ConfigureAwait(false);
        return await runner.RunAsync(StoredReport.Document(report), string.Empty, cancellationToken).ConfigureAwait(false);
    }
}
