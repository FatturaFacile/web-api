// <copyright file="GetMigrationJobQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="GetMigrationJobQuery"/>.</summary>
/// <param name="store">The jobs.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMigrationJobQueryHandler(MigrationJobStore store, IMapper mapper) : IRequestHandler<GetMigrationJobQuery, MigrationJobDto>
{
    /// <inheritdoc/>
    public Task<MigrationJobDto> Handle(GetMigrationJobQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MigrationJobDto> HandleCoreAsync(GetMigrationJobQuery request, CancellationToken cancellationToken) =>
        mapper.Map<MigrationJobDto>(await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
