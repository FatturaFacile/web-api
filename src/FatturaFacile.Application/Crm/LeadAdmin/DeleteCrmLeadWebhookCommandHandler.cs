// <copyright file="DeleteCrmLeadWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="DeleteCrmLeadWebhookCommand"/>.</summary>
/// <param name="endpoints">The addresses.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmLeadWebhookCommandHandler(IRepository<CrmLeadWebhookEndpoint> endpoints, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmLeadWebhookCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmLeadWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmLeadWebhookCommand request, CancellationToken cancellationToken)
    {
        var endpoint = await endpoints.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLeadWebhookEndpoint), request.Id);
        endpoints.Remove(endpoint);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
