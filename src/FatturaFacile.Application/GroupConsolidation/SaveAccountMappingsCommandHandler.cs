// <copyright file="SaveAccountMappingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="SaveAccountMappingsCommand"/>.</summary>
/// <param name="mappings">The mappings.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="views">The views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveAccountMappingsCommandHandler(IRepository<PerimeterAccountMapping> mappings, IRepository<OwnershipNode> nodes, PerimeterViews views, PerimeterAuditor auditor, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveAccountMappingsCommand, IReadOnlyList<AccountMappingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AccountMappingDto>> Handle(SaveAccountMappingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AccountMappingDto>> HandleCoreAsync(SaveAccountMappingsCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireOpenAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var inputs = request.Mappings!;
        var known = (await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false)).Select(n => n.Id).ToHashSet();
        if (inputs.Any(m => (m.NodeId is { } node && !known.Contains(node)) || (m.CounterpartyNodeId is { } other && !known.Contains(other))))
        {
            throw GroupConsolidationErrors.NodeNotFound();
        }

        foreach (var old in await mappings.ListAsync(m => m.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
        {
            mappings.Remove(old);
        }

        List<PerimeterAccountMapping> added = [];
        foreach (var input in inputs)
        {
            var mapping = new PerimeterAccountMapping
            {
                PerimeterId = perimeter.Id,
                NodeId = input.NodeId,
                SourceAccountCode = input.SourceAccountCode!.Trim(),
                GroupAccountCode = input.GroupAccountCode!.Trim(),
                IcTag = string.IsNullOrWhiteSpace(input.IcTag) ? null : input.IcTag,
                CounterpartyNodeId = input.CounterpartyNodeId,
            };
            await mappings.AddAsync(mapping, cancellationToken).ConfigureAwait(false);
            added.Add(mapping);
        }

        PerimeterViews.Invalidate(perimeter);
        await auditor.RecordAsync(perimeter.Id, "mappings_saved", new { count = added.Count }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<AccountMappingDto>>(added.OrderBy(m => m.SourceAccountCode, StringComparer.Ordinal).ToList());
    }
}
