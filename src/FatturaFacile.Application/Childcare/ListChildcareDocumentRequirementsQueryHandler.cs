// <copyright file="ListChildcareDocumentRequirementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareDocumentRequirementsQuery"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="requirements">The forms.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListChildcareDocumentRequirementsQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareDocumentRequirement> requirements,
    IMapper mapper)
    : IRequestHandler<ListChildcareDocumentRequirementsQuery, IReadOnlyList<ChildcareDocumentRequirementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareDocumentRequirementDto>> Handle(ListChildcareDocumentRequirementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareDocumentRequirementDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var all = await requirements.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. all.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).Select(mapper.Map<ChildcareDocumentRequirementDto>)];
    }
}
