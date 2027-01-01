// <copyright file="RotateCrmLeadSourceSecretCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="RotateCrmLeadSourceSecretCommand"/>.</summary>
/// <param name="sources">The sources.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RotateCrmLeadSourceSecretCommandHandler(
    IRepository<CrmLeadSource> sources,
    ISecretProtector protector,
    CrmLeadAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RotateCrmLeadSourceSecretCommand, CrmLeadSourceDetailDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadSourceDetailDto> Handle(RotateCrmLeadSourceSecretCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadSourceDetailDto> HandleCoreAsync(RotateCrmLeadSourceSecretCommand request, CancellationToken cancellationToken)
    {
        var source = await sources.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLeadSource), request.Id);
        var secret = string.Equals(request.Rotate, "api_key", StringComparison.Ordinal) ? null : CrmSecretFactory.Secret();
        var key = string.Equals(request.Rotate, "webhook_secret", StringComparison.Ordinal) ? null : CrmSecretFactory.ApiKey();
        if (secret is not null)
        {
            source.WebhookSecret = protector.Protect(secret);
        }

        if (key is not null)
        {
            source.ApiKeyHash = CrmSecretFactory.Hash(key);
            source.ApiKeyPrefix = key[..12];
        }

        sources.Update(source);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync("LEAD_SOURCE_CREDENTIALS_ROTATED", nameof(CrmLeadSource), source.Id, details: null, cancellationToken).ConfigureAwait(false);
        return CrmLeadSourceDetailDto.From(source) with { WebhookSecret = secret, ApiKey = key };
    }
}
