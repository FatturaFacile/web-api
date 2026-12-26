// <copyright file="UpdateOaiAnnuaireCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="UpdateOaiAnnuaireCommand"/>. An empty answer keeps the stored registration.</summary>
/// <param name="annuaire">The registrations.</param>
/// <param name="gateway">The client.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateOaiAnnuaireCommandHandler(OaiAnnuaire annuaire, OaiGatewayClient gateway, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOaiAnnuaireCommand, JsonElement>
{
    private static readonly string[] Members = ["start_date", "company", "signatory", "proof_of_authority", "place", "previous_platform"];

    /// <inheritdoc/>
    public Task<JsonElement> Handle(UpdateOaiAnnuaireCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JsonElement> HandleCoreAsync(UpdateOaiAnnuaireCommand request, CancellationToken cancellationToken)
    {
        var (row, target) = await annuaire.OpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var payload = new JsonObject(Members.Where(request.Body.ContainsKey).Select(n => KeyValuePair.Create(n, request.Body[n]?.DeepClone())));
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.UpdateAnnuaire(row.FiscalId, payload), cancellationToken).ConfigureAwait(false);
        var answer = OaiAnnuaire.Clean(reply.Record);
        if (answer.Count > 0)
        {
            row.AnnuaireJson = answer.ToJsonString();
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OaiAnnuaire.Element(row.AnnuaireJson);
    }
}
