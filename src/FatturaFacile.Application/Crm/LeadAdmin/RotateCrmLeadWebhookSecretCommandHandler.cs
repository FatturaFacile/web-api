// <copyright file="RotateCrmLeadWebhookSecretCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="RotateCrmLeadWebhookSecretCommand"/>.</summary>
/// <param name="endpoints">The addresses.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RotateCrmLeadWebhookSecretCommandHandler(
    IRepository<CrmLeadWebhookEndpoint> endpoints,
    ISecretProtector protector,
    CrmLeadAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RotateCrmLeadWebhookSecretCommand, CrmLeadWebhookDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadWebhookDto> Handle(RotateCrmLeadWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadWebhookDto> HandleCoreAsync(RotateCrmLeadWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        var endpoint = await endpoints.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLeadWebhookEndpoint), request.Id);
        var secret = CrmSecretFactory.Secret();
        endpoint.Secret = protector.Protect(secret);
        endpoints.Update(endpoint);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync("LEAD_WEBHOOK_SECRET_ROTATED", nameof(CrmLeadWebhookEndpoint), endpoint.Id, details: null, cancellationToken).ConfigureAwait(false);
        return CrmLeadWebhookDto.From(endpoint) with { Secret = secret };
    }
}
