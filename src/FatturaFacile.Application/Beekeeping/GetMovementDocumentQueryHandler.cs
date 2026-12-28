// <copyright file="GetMovementDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetMovementDocumentQuery"/>.
/// </summary>
/// <param name="movements">The movements.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="kit">The document support.</param>
public sealed class GetMovementDocumentQueryHandler(
    IRepository<NomadismMovement> movements,
    IRepository<Apiary> apiaries,
    BeekeepingDocumentKit kit)
    : IRequestHandler<GetMovementDocumentQuery, BeekeepingFile>
{
    /// <inheritdoc/>
    public Task<BeekeepingFile> Handle(GetMovementDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Describe(Apiary apiary) => $"{apiary.Code} - {apiary.Name} ({apiary.RegistryCode ?? "-"})";

    private async Task<BeekeepingFile> HandleCoreAsync(GetMovementDocumentQuery request, CancellationToken cancellationToken)
    {
        var movement = await movements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.MovementNotFound();
        var origin = await apiaries.GetByIdAsync(movement.OriginApiaryId, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.ApiaryNotFound();
        var destination = movement.DestinationApiaryId is { } destinationId
            ? await apiaries.GetByIdAsync(destinationId, cancellationToken).ConfigureAwait(false)
            : null;
        var labels = await kit
            .TextsAsync(cancellationToken, "document_number", "movement_kind", "origin", "destination", "counterpart", "subject", "target_flora", "vehicle_plate", "departure", "arrival")
            .ConfigureAwait(false);
        var kind = await kit.TextAsync("kind_" + movement.Kind, cancellationToken).ConfigureAwait(false);
        var subject = await kit.TextAsync("subject_" + movement.Subject, cancellationToken).ConfigureAwait(false);
        var flora = movement.TargetFlora is null ? string.Empty : await kit.TextAsync("origin_" + movement.TargetFlora, cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<string>> rows =
        [
            [labels[1], kind],
            [labels[2], Describe(origin)],
            [labels[3], destination is null ? movement.DestinationLabel ?? string.Empty : Describe(destination)],
            [labels[4], movement.Counterpart ?? string.Empty],
            [labels[5], string.Create(CultureInfo.InvariantCulture, $"{subject}: {movement.Quantity}")],
            [labels[6], flora],
            [labels[7], movement.VehiclePlate ?? string.Empty],
            [labels[8], BeekeepingDocumentKit.Date(movement.DepartureDate)],
            [labels[9], movement.ArrivalDate is { } arrival ? BeekeepingDocumentKit.Date(arrival) : string.Empty],
        ];
        var title = await kit.TextAsync(string.Equals(origin.Country, "CH", StringComparison.Ordinal) ? "movement_title_ch" : "movement_title_it", cancellationToken).ConfigureAwait(false);
        var signature = await kit.TextAsync("signature", cancellationToken).ConfigureAwait(false);
        return await kit
            .TableAsync(title, [labels[0], movement.DocumentNumber], rows, [signature + ": ______________________"], movement.DocumentNumber + ".pdf", cancellationToken)
            .ConfigureAwait(false);
    }
}
