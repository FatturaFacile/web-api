// <copyright file="PlanMovementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="PlanMovementCommand"/>.
/// </summary>
/// <param name="movements">The movements.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PlanMovementCommandHandler(
    IRepository<NomadismMovement> movements,
    IRepository<Apiary> apiaries,
    IRepository<Hive> hives,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<PlanMovementCommand, NomadismMovementDto>
{
    /// <inheritdoc/>
    public Task<NomadismMovementDto> Handle(PlanMovementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureComplete(PlanMovementCommand request)
    {
        var nomadism = string.Equals(request.Kind, "nomadism", StringComparison.Ordinal);
        if (nomadism && request.DestinationApiaryId is null && string.IsNullOrWhiteSpace(request.DestinationLabel))
        {
            throw BeekeepingErrors.MovementDestinationRequired();
        }

        if (nomadism && string.IsNullOrWhiteSpace(request.TargetFlora))
        {
            throw BeekeepingErrors.MovementFloraRequired();
        }

        if (!nomadism && string.IsNullOrWhiteSpace(request.Counterpart))
        {
            throw BeekeepingErrors.MovementCounterpartRequired();
        }

        if (request.DestinationApiaryId == request.OriginApiaryId)
        {
            throw BeekeepingErrors.MovementSameApiary();
        }
    }

    private async Task<NomadismMovementDto> HandleCoreAsync(PlanMovementCommand request, CancellationToken cancellationToken)
    {
        var originId = request.OriginApiaryId!.Value;
        await EnsureApiaryAsync(originId, "origin_apiary_id", cancellationToken).ConfigureAwait(false);
        if (request.DestinationApiaryId is { } destinationId)
        {
            await EnsureApiaryAsync(destinationId, "destination_apiary_id", cancellationToken).ConfigureAwait(false);
        }

        EnsureComplete(request);
        await EnsureAvailableAsync(request, originId, cancellationToken).ConfigureAwait(false);

        var departure = request.DepartureDate!.Value;
        var prefix = string.Create(CultureInfo.InvariantCulture, $"MOV-{departure.Year}-");
        var issued = await movements.CountAsync(m => m.DocumentNumber.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        var movement = new NomadismMovement
        {
            DocumentNumber = prefix + (issued + 1).ToString("D4", CultureInfo.InvariantCulture),
            Kind = request.Kind!,
            OriginApiaryId = originId,
            DestinationApiaryId = request.DestinationApiaryId,
            DestinationLabel = request.DestinationLabel,
            DestinationRegistryCode = request.DestinationRegistryCode,
            Counterpart = request.Counterpart,
            TargetFlora = request.TargetFlora,
            Subject = request.Subject ?? "hives",
            Quantity = request.Quantity!.Value,
            VehiclePlate = request.VehiclePlate?.Trim().ToUpperInvariant(),
            DepartureDate = departure,
            ReturnDate = request.ReturnDate,
            Status = "planned",
            Notes = request.Notes,
        };
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<NomadismMovementDto>(movement);
    }

    private async Task EnsureApiaryAsync(Guid apiaryId, string field, CancellationToken cancellationToken)
    {
        if (!await apiaries.AnyAsync(a => a.Id == apiaryId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(field, "The selected apiary is invalid.");
        }
    }

    private async Task EnsureAvailableAsync(PlanMovementCommand request, Guid originId, CancellationToken cancellationToken)
    {
        // Purchased units are not in the origin apiary yet and queens are not counted as hives.
        if (string.Equals(request.Kind, "purchase", StringComparison.Ordinal) || string.Equals(request.Subject, "queens", StringComparison.Ordinal))
        {
            return;
        }

        var available = await hives.CountAsync(
            h => h.ApiaryId == originId && (h.Status == "active" || h.Status == "orphaned" || h.Status == "queenless_cell"),
            cancellationToken).ConfigureAwait(false);
        if (request.Quantity!.Value > available)
        {
            throw BeekeepingErrors.MovementQuantityExceedsHives(available);
        }
    }
}
