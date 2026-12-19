// <copyright file="ListSignatureEnvelopesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="ListSignatureEnvelopesQuery"/>.</summary>
/// <param name="envelopes">The envelopes.</param>
/// <param name="recipients">The recipients.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListSignatureEnvelopesQueryHandler(
    IRepository<SignatureEnvelope> envelopes,
    IRepository<SignatureRecipient> recipients,
    SignaturePresenter presenter,
    IGridQuery gridQuery)
    : IRequestHandler<ListSignatureEnvelopesQuery, GridResult<SignatureEnvelopeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SignatureEnvelopeDto>> Handle(ListSignatureEnvelopesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SignatureEnvelopeDto>> HandleCoreAsync(ListSignatureEnvelopesQuery request, CancellationToken cancellationToken)
    {
        var query = envelopes.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(e => e.Status == status);
        }

        if (!string.IsNullOrEmpty(request.Level))
        {
            var level = request.Level;
            query = query.Where(e => e.RequiredLevel == level);
        }

        if (!string.IsNullOrEmpty(request.Jurisdiction))
        {
            var jurisdiction = request.Jurisdiction;
            query = query.Where(e => e.Jurisdiction == jurisdiction);
        }

        if (!string.IsNullOrEmpty(request.Provider))
        {
            var provider = request.Provider;
            query = query.Where(e => e.Provider == provider);
        }

        if (!string.IsNullOrEmpty(request.SignableType))
        {
            var type = request.SignableType;
            query = query.Where(e => e.SignableType == type);
        }

        if (request.SignableId is { } signableId)
        {
            query = query.Where(e => e.SignableId == signableId);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            var matching = recipients.Query().Where(r => r.FullName.ToLowerInvariant().Contains(term) || r.Email.ToLowerInvariant().Contains(term)).Select(r => r.EnvelopeId);
            query = query.Where(e => e.Title.ToLowerInvariant().Contains(term) || e.VerificationCode.ToLowerInvariant().Contains(term) || matching.Contains(e.Id));
        }

        var ordered = query.OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id);
        var result = await gridQuery.ExecuteAsync(ordered, SignatureListing.Envelopes, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } paged)
        {
            return result.Map(row => presenter.Map(row, new Dictionary<Guid, IReadOnlyList<SignatureRecipientDto>>()));
        }

        var map = await presenter.RecipientsAsync([.. paged.Items.Select(e => e.Id)], cancellationToken).ConfigureAwait(false);
        return result.Map(row => presenter.Map(row, map));
    }
}
