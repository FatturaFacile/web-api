// <copyright file="PagoPaIuvAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Gives out the payment identifiers (IUV) and the notice numbers of a configuration, one after the other.</summary>
/// <param name="sequences">The progressive numbers.</param>
public sealed class PagoPaIuvAllocator(IRepository<PagoPaIuvSequence> sequences)
{
    private readonly Dictionary<Guid, PagoPaIuvSequence> _tracked = [];

    /// <summary>Takes the next number of a configuration; the caller saves.</summary>
    /// <param name="config">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The IUV and the notice number.</returns>
    public Task<(string Iuv, string NoticeNumber)> NextAsync(PagoPaIntermediaryConfig config, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(config);
        return NextCoreAsync(config, cancellationToken);
    }

    private async Task<(string Iuv, string NoticeNumber)> NextCoreAsync(PagoPaIntermediaryConfig config, CancellationToken cancellationToken)
    {
        var sequence = await SequenceAsync(config.Id, cancellationToken).ConfigureAwait(false);
        var next = sequence.LastSequence + 1;
        var numbers = PagoPaNotices.Build(config.AuxDigit, config.ApplicationCode, config.SegregationCode, next);
        sequence.LastSequence = next;
        return numbers;
    }

    private async Task<PagoPaIuvSequence> SequenceAsync(Guid configId, CancellationToken cancellationToken)
    {
        if (_tracked.TryGetValue(configId, out var known))
        {
            return known;
        }

        var stored = (await sequences.ListAsync(s => s.ConfigId == configId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var sequence = stored is null ? null : await sequences.GetByIdAsync(stored.Id, cancellationToken).ConfigureAwait(false);
        if (sequence is null)
        {
            sequence = new PagoPaIuvSequence { ConfigId = configId };
            await sequences.AddAsync(sequence, cancellationToken).ConfigureAwait(false);
        }

        _tracked[configId] = sequence;
        return sequence;
    }
}
