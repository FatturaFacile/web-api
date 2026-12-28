// <copyright file="GetApiaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetApiaryQuery"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetApiaryQueryHandler(IRepository<Apiary> apiaries, IRepository<Hive> hives, IMapper mapper)
    : IRequestHandler<GetApiaryQuery, ApiaryDto>
{
    /// <inheritdoc/>
    public Task<ApiaryDto> Handle(GetApiaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ApiaryDto> HandleCoreAsync(GetApiaryQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var apiary = await apiaries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.ApiaryNotFound();
        var count = await hives.CountAsync(h => h.ApiaryId == id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<ApiaryDto>(apiary) with { HivesCount = count };
    }
}
