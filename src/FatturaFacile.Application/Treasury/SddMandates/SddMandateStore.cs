// <copyright file="SddMandateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Reads mandates and appends to their consent log.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="events">The consent log.</param>
/// <param name="actor">The acting user and clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SddMandateStore(IRepository<SddMandate> mandates, IRepository<SddMandateEvent> events, ClosingActor actor, IMapper mapper)
{
    /// <summary>Gets a mandate.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored row.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The mandate does not exist.</exception>
    public async Task<SddMandate> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await mandates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SddMandateErrors.NotFound();

    /// <summary>Appends an entry to the consent log of a mandate; the caller saves.</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="eventType">The type.</param>
    /// <param name="payload">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry is tracked.</returns>
    public Task LogAsync(SddMandate mandate, string eventType, object payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        ArgumentNullException.ThrowIfNull(payload);
        return events.AddAsync(
            new SddMandateEvent
            {
                MandateId = mandate.Id,
                Event = eventType,
                Payload = JsonSerializer.Serialize(payload),
                ActorId = actor.Id,
                OccurredAt = actor.UtcNow,
            },
            cancellationToken);
    }

    /// <summary>Presents a mandate with its consent log.</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<SddMandateDto> PresentAsync(SddMandate mandate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        return PresentCoreAsync(mandate, cancellationToken);
    }

    private async Task<SddMandateDto> PresentCoreAsync(SddMandate mandate, CancellationToken cancellationToken)
    {
        var id = mandate.Id;
        var rows = await events.ListAsync(e => e.MandateId == id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<SddMandateDto>(mandate) with { Events = mapper.Map<IReadOnlyList<SddMandateEventDto>>(rows.OrderBy(e => e.OccurredAt).ThenBy(e => e.Id).ToList()) };
    }
}
