// <copyright file="GetAccessOptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="GetAccessOptionsQuery"/>.
/// </summary>
/// <param name="modules">The module permission catalogue.</param>
public sealed class GetAccessOptionsQueryHandler(IRepository<ModulePermission> modules)
    : IRequestHandler<GetAccessOptionsQuery, AccessOptionsDto>
{
    /// <inheritdoc/>
    public Task<AccessOptionsDto> Handle(GetAccessOptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AccessOptionsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var catalogue = await modules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return new AccessOptionsDto
        {
            Roles = AdminAccessCatalog.Roles,
            Modules = [.. catalogue.Select(m => m.Module).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)],
            Levels = AdminAccessCatalog.Levels,
        };
    }
}
