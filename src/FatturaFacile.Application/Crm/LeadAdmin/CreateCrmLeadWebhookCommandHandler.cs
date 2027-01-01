// <copyright file="CreateCrmLeadWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="CreateCrmLeadWebhookCommand"/>.</summary>
/// <param name="endpoints">The addresses.</param>
/// <param name="sources">The sources.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCrmLeadWebhookCommandHandler(
    IRepository<CrmLeadWebhookEndpoint> endpoints,
    IRepository<CrmLeadSource> sources,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCrmLeadWebhookCommand, CrmLeadWebhookDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadWebhookDto> Handle(CreateCrmLeadWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadWebhookDto> HandleCoreAsync(CreateCrmLeadWebhookCommand request, CancellationToken cancellationToken)
    {
        if (request.LeadSourceId is { } sourceId && !await sources.AnyAsync(s => s.Id == sourceId, cancellationToken).ConfigureAwait(false))
        {
            throw CrmReferences.Unknown("lead_source_id");
        }

        var secret = CrmSecretFactory.Secret();
        var endpoint = new CrmLeadWebhookEndpoint
        {
            Name = request.Name!,
            Provider = request.Provider ?? "generic",
            LeadSourceId = request.LeadSourceId,
            DuplicateStrategy = request.DuplicateStrategy ?? "notify",
            FieldMap = CrmFieldMap.Write(request.FieldMap),
            Token = Guid.NewGuid().ToString("D"),
            Secret = protector.Protect(secret),
        };
        await endpoints.AddAsync(endpoint, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmLeadWebhookDto.From(endpoint) with { Secret = secret };
    }
}
