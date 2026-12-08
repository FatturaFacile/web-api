// <copyright file="ResubmitFpaDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Handles <see cref="ResubmitFpaDocumentCommand"/>: same number and date, a new ProgressivoInvio.
/// </summary>
/// <param name="documents">The envelopes.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="configurations">The SDI configurations.</param>
/// <param name="sequence">The progressive sequence.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ResubmitFpaDocumentCommandHandler(
    IRepository<FpaDocument> documents,
    IRepository<Tenant> tenants,
    IRepository<SdiConfiguration> configurations,
    ISdiProgressiveSequence sequence,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<ResubmitFpaDocumentCommand, FpaDocumentDto>
{
    /// <inheritdoc />
    public Task<FpaDocumentDto> Handle(ResubmitFpaDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FpaDocumentDto> HandleCoreAsync(ResubmitFpaDocumentCommand request, CancellationToken cancellationToken)
    {
        var rejected = await RejectedEnvelopeRule.LoadAsync(documents, request.Id, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        var tenantId = rejected.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);

        var counter = await sequence.NextAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var configuration = (await configurations.ListAsync(c => c.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var extension = rejected.FileName?.EndsWith(".p7m", StringComparison.Ordinal) == true ? "xml.p7m" : "xml";

        var revision = new FpaDocument(rejected.Direction, rejected.FormatTransmission, rejected.DocumentType);
        revision.AssignTenant(rejected.TenantId);
        revision.LinkSources(rejected.InvoiceId, passiveInvoiceId: null);
        revision.LinkParent(rejected.Id);
        revision.Describe(rejected.FormatTransmission, rejected.DocumentType, rejected.DocumentNumber, rejected.DocumentDate);
        revision.NameFile(SdiFileNames.ForRevision(tenant, configuration, counter, extension), SdiFileNames.Encode(counter));
        revision.SetRecipient(rejected.RecipientCode, rejected.RecipientPec);
        await documents.AddAsync(revision, cancellationToken).ConfigureAwait(false);
        return mapper.Map<FpaDocumentDto>(revision);
    }
}
