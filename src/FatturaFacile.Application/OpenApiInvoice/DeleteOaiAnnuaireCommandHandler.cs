// <copyright file="DeleteOaiAnnuaireCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="DeleteOaiAnnuaireCommand"/>.</summary>
/// <param name="annuaire">The registrations.</param>
/// <param name="gateway">The client.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteOaiAnnuaireCommandHandler(OaiAnnuaire annuaire, OaiGatewayClient gateway, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteOaiAnnuaireCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOaiAnnuaireCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteOaiAnnuaireCommand request, CancellationToken cancellationToken)
    {
        var (row, target) = await annuaire.OpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        _ = await gateway.SendAsync(target, OaiGatewayRequest.DeleteAnnuaire(row.FiscalId), cancellationToken).ConfigureAwait(false);
        row.AnnuaireJson = null;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
