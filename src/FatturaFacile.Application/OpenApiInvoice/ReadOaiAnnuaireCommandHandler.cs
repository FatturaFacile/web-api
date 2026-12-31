// <copyright file="ReadOaiAnnuaireCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ReadOaiAnnuaireCommand"/>.</summary>
/// <param name="annuaire">The registrations.</param>
/// <param name="gateway">The client.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReadOaiAnnuaireCommandHandler(OaiAnnuaire annuaire, OaiGatewayClient gateway, IUnitOfWork unitOfWork)
    : IRequestHandler<ReadOaiAnnuaireCommand, JsonElement>
{
    /// <inheritdoc/>
    public Task<JsonElement> Handle(ReadOaiAnnuaireCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JsonElement> HandleCoreAsync(ReadOaiAnnuaireCommand request, CancellationToken cancellationToken)
    {
        var (row, target) = await annuaire.OpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.GetAnnuaire(row.FiscalId), cancellationToken).ConfigureAwait(false);
        row.AnnuaireJson = OaiAnnuaire.Clean(reply.Record).ToJsonString();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OaiAnnuaire.Element(row.AnnuaireJson);
    }
}
