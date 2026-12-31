// <copyright file="ListAdrDriversQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Lists the drivers.</summary>
/// <param name="drivers">The drivers dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
/// <param name="clock">The clock dependency.</param>
public sealed class ListAdrDriversQueryHandler(
    IRepository<AdrDriverCertificate> drivers,
    IMapper mapper,
    IDateTimeProvider clock)
    : IRequestHandler<ListAdrDriversQuery, IReadOnlyList<AdrDriverCertificateDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<AdrDriverCertificateDto>> Handle(ListAdrDriversQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var found = await drivers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var ordered = found.OrderBy(d => d.DriverName, StringComparer.OrdinalIgnoreCase).ToList();
        var views = mapper.Map<IReadOnlyList<AdrDriverCertificateDto>>(ordered);
        return [.. views.Select(d => Flag(d, today))];
    }

    private static AdrDriverCertificateDto Flag(AdrDriverCertificateDto driver, DateOnly today) => driver with { IsExpired = driver.CfpAdrExpiryDate < today };
}
