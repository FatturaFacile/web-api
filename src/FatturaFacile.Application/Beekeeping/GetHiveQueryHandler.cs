// <copyright file="GetHiveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetHiveQuery"/>.
/// </summary>
/// <param name="hives">The hives.</param>
/// <param name="factory">The hive view factory.</param>
public sealed class GetHiveQueryHandler(IRepository<Hive> hives, HiveDtoFactory factory) : IRequestHandler<GetHiveQuery, HiveDto>
{
    /// <inheritdoc/>
    public Task<HiveDto> Handle(GetHiveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HiveDto> HandleCoreAsync(GetHiveQuery request, CancellationToken cancellationToken)
    {
        var hive = await hives.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.HiveNotFound();
        return await factory.CreateAsync(hive, cancellationToken).ConfigureAwait(false);
    }
}
