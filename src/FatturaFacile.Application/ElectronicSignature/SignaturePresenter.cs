// <copyright file="SignaturePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Builds the envelopes as the API shows them, with their recipients in the order they sign.</summary>
/// <param name="recipients">The recipients.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SignaturePresenter(IRepository<SignatureRecipient> recipients, IMapper mapper)
{
    /// <summary>Builds an envelope with its recipients.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The envelope with its recipients.</returns>
    public Task<SignatureEnvelopeDto> DetailAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return DetailCoreAsync(envelope, cancellationToken);
    }

    /// <summary>Loads the recipients of some envelopes in one query.</summary>
    /// <param name="envelopeIds">The envelopes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipients of every envelope, in the order they sign.</returns>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<SignatureRecipientDto>>> RecipientsAsync(IReadOnlyCollection<Guid> envelopeIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelopeIds);
        return RecipientsCoreAsync(envelopeIds, cancellationToken);
    }

    /// <summary>Builds an envelope from recipients that were already loaded.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="byEnvelope">The recipients by envelope.</param>
    /// <returns>The envelope with the recipients that belong to it.</returns>
    public SignatureEnvelopeDto Map(SignatureEnvelope envelope, IReadOnlyDictionary<Guid, IReadOnlyList<SignatureRecipientDto>> byEnvelope)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(byEnvelope);
        var dto = mapper.Map<SignatureEnvelopeDto>(envelope);
        dto.Recipients = byEnvelope.TryGetValue(envelope.Id, out var list) ? list : [];
        return dto;
    }

    private async Task<SignatureEnvelopeDto> DetailCoreAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        var byEnvelope = await RecipientsCoreAsync([envelope.Id], cancellationToken).ConfigureAwait(false);
        return Map(envelope, byEnvelope);
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyList<SignatureRecipientDto>>> RecipientsCoreAsync(IReadOnlyCollection<Guid> envelopeIds, CancellationToken cancellationToken)
    {
        var rows = await recipients.ListAsync(r => envelopeIds.Contains(r.EnvelopeId), cancellationToken).ConfigureAwait(false);
        return rows
            .OrderBy(r => r.SigningOrder)
            .ThenBy(r => r.Id)
            .GroupBy(r => r.EnvelopeId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<SignatureRecipientDto>)[.. g.Select(mapper.Map<SignatureRecipientDto>)]);
    }
}
