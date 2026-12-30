// <copyright file="GetSdsAudienceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Previews the audience.</summary>
/// <param name="revisions">The revisions dependency.</param>
/// <param name="contacts">The contacts dependency.</param>
/// <param name="audience">The audience dependency.</param>
/// <param name="dispatcher">The dispatcher dependency.</param>
public sealed class GetSdsAudienceQueryHandler(
    IRepository<SdsDocumentRevision> revisions,
    IRepository<Contact> contacts,
    SdsAudienceResolver audience,
    SdsDispatcher dispatcher)
    : IRequestHandler<GetSdsAudienceQuery, SdsAudienceDto>
{
    /// <inheritdoc/>
    public Task<SdsAudienceDto> Handle(GetSdsAudienceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdsAudienceDto> HandleCoreAsync(GetSdsAudienceQuery request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.RevisionId, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_sds_revision_not_found");
        var eligible = await audience.CustomersWhoBoughtAsync(revision.ProductId, cancellationToken).ConfigureAwait(false);
        var reached = new List<Guid>();
        foreach (var customerId in eligible)
        {
            if (await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false) is { } customer
                && !await dispatcher.AlreadyDeliveredAsync(customerId, revision.Id, cancellationToken).ConfigureAwait(false))
            {
                var current = await dispatcher.ResolveAsync(customer, revision.ProductId, language: null, cancellationToken).ConfigureAwait(false);
                if (!string.Equals(revision.Status, SdsDocumentRevision.Active, StringComparison.Ordinal) || current?.Id == revision.Id)
                {
                    reached.Add(customerId);
                }
            }
        }

        return new SdsAudienceDto(eligible.Count, reached.Count, reached);
    }
}
