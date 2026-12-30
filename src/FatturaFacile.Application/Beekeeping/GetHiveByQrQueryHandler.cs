// <copyright file="GetHiveByQrQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetHiveByQrQuery"/>.
/// </summary>
/// <param name="hives">The hives.</param>
/// <param name="factory">The hive view factory.</param>
public sealed class GetHiveByQrQueryHandler(IRepository<Hive> hives, HiveDtoFactory factory) : IRequestHandler<GetHiveByQrQuery, HiveDto>
{
    /// <inheritdoc/>
    public Task<HiveDto> Handle(GetHiveByQrQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HiveDto> HandleCoreAsync(GetHiveByQrQuery request, CancellationToken cancellationToken)
    {
        var token = request.Token;
        var found = await hives.ListAsync(h => h.QrToken == token, cancellationToken).ConfigureAwait(false);
        var hive = found.Count > 0 ? found[0] : throw BeekeepingErrors.HiveNotFound();
        return await factory.CreateAsync(hive, cancellationToken).ConfigureAwait(false);
    }
}
