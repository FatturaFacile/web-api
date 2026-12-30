// <copyright file="PublishSdsRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Publishes a revision.</summary>
/// <param name="revisions">The revisions dependency.</param>
/// <param name="contacts">The contacts dependency.</param>
/// <param name="audience">The audience dependency.</param>
/// <param name="dispatcher">The dispatcher dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="currentUser">The currentUser dependency.</param>
/// <param name="clock">The clock dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
public sealed class PublishSdsRevisionCommandHandler(
    IRepository<SdsDocumentRevision> revisions,
    IRepository<Contact> contacts,
    SdsAudienceResolver audience,
    SdsDispatcher dispatcher,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<PublishSdsRevisionCommand, SdsRevisionDto>
{
    /// <inheritdoc/>
    public Task<SdsRevisionDto> Handle(PublishSdsRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdsRevisionDto> HandleCoreAsync(PublishSdsRevisionCommand request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.RevisionId, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_sds_revision_not_found");
        if (!string.Equals(revision.Status, SdsDocumentRevision.Draft, StringComparison.Ordinal))
        {
            throw DangerousGoodsErrors.Rule("dg_sds_revision_not_draft", ("version", revision.VersionNumber));
        }

        var (productId, language) = (revision.ProductId, revision.Language);
        foreach (var previous in await revisions.ListAsync(r => r.ProductId == productId && r.Language == language && r.Status == SdsDocumentRevision.Active, cancellationToken).ConfigureAwait(false))
        {
            previous.Status = SdsDocumentRevision.Superseded;
            revisions.Update(previous);
        }

        revision.Status = SdsDocumentRevision.Active;
        revision.PublishedByUserId = currentUser.UserId;
        revision.PublishedAt = clock.UtcNow;
        revisions.Update(revision);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        foreach (var customerId in await audience.CustomersWhoBoughtAsync(productId, cancellationToken).ConfigureAwait(false))
        {
            if (await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false) is { } customer
                && (await dispatcher.ResolveAsync(customer, productId, language: null, cancellationToken).ConfigureAwait(false))?.Id == revision.Id
                && !await dispatcher.AlreadyDeliveredAsync(customerId, revision.Id, cancellationToken).ConfigureAwait(false))
            {
                _ = await dispatcher.DeliverAsync(customer, revision, "revision_update_12m", cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SdsRevisionDto>(revision);
    }
}
