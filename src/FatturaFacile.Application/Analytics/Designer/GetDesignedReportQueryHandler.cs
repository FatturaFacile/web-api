// <copyright file="GetDesignedReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Reads a designed report.</summary>
/// <param name="access">The access rules.</param>
public sealed class GetDesignedReportQueryHandler(DesignedReportAccess access) : IRequestHandler<GetDesignedReportQuery, DesignedReportDto>
{
    /// <inheritdoc/>
    public Task<DesignedReportDto> Handle(GetDesignedReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DesignedReportDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken) =>
        access.Map(await access.FindAsync(id, cancellationToken).ConfigureAwait(false));
}
