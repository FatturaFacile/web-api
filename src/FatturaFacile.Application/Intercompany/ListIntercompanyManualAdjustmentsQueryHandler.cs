// <copyright file="ListIntercompanyManualAdjustmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ListIntercompanyManualAdjustmentsQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="adjustments">The manual adjustments.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListIntercompanyManualAdjustmentsQueryHandler(
    IntercompanyRunAccess access,
    IRepository<IntercompanyManualAdjustment> adjustments,
    IMapper mapper)
    : IRequestHandler<ListIntercompanyManualAdjustmentsQuery, IReadOnlyList<IntercompanyManualAdjustmentDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<IntercompanyManualAdjustmentDto>> Handle(ListIntercompanyManualAdjustmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntercompanyManualAdjustmentDto>> HandleCoreAsync(ListIntercompanyManualAdjustmentsQuery request, CancellationToken cancellationToken)
    {
        var (run, _) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        var rows = await adjustments.ListAsync(a => a.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).Select(mapper.Map<IntercompanyManualAdjustmentDto>)];
    }
}
