// <copyright file="ListCrmAutomationSequencesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Handles <see cref="ListCrmAutomationSequencesQuery"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="steps">The steps.</param>
public sealed class ListCrmAutomationSequencesQueryHandler(
    IRepository<CrmAutomationSequence> sequences,
    IRepository<CrmAutomationStep> steps)
    : IRequestHandler<ListCrmAutomationSequencesQuery, IReadOnlyList<CrmAutomationSequenceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmAutomationSequenceDto>> Handle(ListCrmAutomationSequencesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmAutomationSequenceDto>> HandleCoreAsync(ListCrmAutomationSequencesQuery request, CancellationToken cancellationToken)
    {
        var rows = await sequences.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var wanted = rows
            .Where(s => request.Id is null || s.Id == request.Id)
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (request.Id is { } id && wanted.Count == 0)
        {
            throw EntityNotFoundException.For(nameof(CrmAutomationSequence), id);
        }

        var ids = wanted.ConvertAll(s => s.Id);
        var byId = (await steps.ListAsync(s => ids.Contains(s.SequenceId), cancellationToken).ConfigureAwait(false)).ToLookup(s => s.SequenceId);
        return [.. wanted.Select(s => CrmAutomationSequenceDto.From(s, byId[s.Id]))];
    }
}
