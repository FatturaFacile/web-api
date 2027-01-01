// <copyright file="SaveCrmLeadSourceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="SaveCrmLeadSourceCommand"/>.</summary>
/// <param name="sources">The sources.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmLeadSourceCommandHandler(
    IRepository<CrmLeadSource> sources,
    ISecretProtector protector,
    CrmLeadAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmLeadSourceCommand, CrmLeadSourceDetailDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadSourceDetailDto> Handle(SaveCrmLeadSourceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadSourceDetailDto> HandleCoreAsync(SaveCrmLeadSourceCommand request, CancellationToken cancellationToken)
    {
        CrmLeadSource source;
        if (request.Id is { } id)
        {
            source = await sources.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(CrmLeadSource), id);
            sources.Update(source);
        }
        else
        {
            source = new CrmLeadSource();
            await sources.AddAsync(source, cancellationToken).ConfigureAwait(false);
        }

        if (request.Code is { } code && !string.Equals(code, source.Code, StringComparison.Ordinal))
        {
            if (await sources.AnyAsync(s => s.Code == code, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_code_taken", "code", "The code is already in use.");
            }

            source.Code = code;
        }

        source.Name = request.Name ?? source.Name;
        source.Type = request.Type ?? source.Type;
        source.IsActive = request.IsActive ?? source.IsActive;
        if (request.AllowedOrigins.HasValue)
        {
            source.AllowedOrigins = request.AllowedOrigins.Value is { Count: > 0 } origins ? JsonSerializer.Serialize(origins) : null;
        }

        if (request.FieldMapping.HasValue)
        {
            source.FieldMapping = CrmFieldMap.Write(request.FieldMapping.Value);
        }

        source.DefaultProductLine = request.DefaultProductLine.HasValue ? request.DefaultProductLine.Value : source.DefaultProductLine;
        string? secret = null;
        string? key = null;
        if (request.Id is null)
        {
            secret = CrmSecretFactory.Secret();
            key = CrmSecretFactory.ApiKey();
            source.WebhookSecret = protector.Protect(secret);
            source.ApiKeyHash = CrmSecretFactory.Hash(key);
            source.ApiKeyPrefix = key[..12];
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (secret is not null)
        {
            await audit.RecordAsync("LEAD_SOURCE_CREDENTIALS_ROTATED", nameof(CrmLeadSource), source.Id, details: null, cancellationToken).ConfigureAwait(false);
        }

        return CrmLeadSourceDetailDto.From(source) with { WebhookSecret = secret, ApiKey = key };
    }
}
