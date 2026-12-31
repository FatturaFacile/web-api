// <copyright file="DeleteOaiConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="DeleteOaiConfigurationCommand"/>. The local row stays when the service refuses.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteOaiConfigurationCommandHandler(OaiStore store, OaiGatewayClient gateway, IRepository<OaiCompanyConfiguration> configurations, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteOaiConfigurationCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOaiConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteOaiConfigurationCommand request, CancellationToken cancellationToken)
    {
        var row = await store.RequireConfigurationAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        _ = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.DeleteConfiguration(row.Country, row.FiscalId), cancellationToken).ConfigureAwait(false);
        configurations.Remove(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
