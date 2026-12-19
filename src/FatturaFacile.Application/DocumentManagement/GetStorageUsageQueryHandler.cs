// <copyright file="GetStorageUsageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetStorageUsageQuery"/>.</summary>
/// <param name="quota">The quota.</param>
public sealed class GetStorageUsageQueryHandler(DmsQuota quota) : IRequestHandler<GetStorageUsageQuery, DmsStorageUsageDto>
{
    /// <inheritdoc/>
    public Task<DmsStorageUsageDto> Handle(GetStorageUsageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return quota.UsageAsync(cancellationToken);
    }
}
