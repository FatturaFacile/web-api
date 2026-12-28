// <copyright file="SaveHiveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="SaveHiveCommand"/>.
/// </summary>
/// <param name="hives">The hives.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="guard">The withdrawal guard.</param>
/// <param name="factory">The hive view factory.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveHiveCommandHandler(
    IRepository<Hive> hives,
    IRepository<Apiary> apiaries,
    WithdrawalGuard guard,
    HiveDtoFactory factory,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveHiveCommand, HiveDto>
{
    private const string TokenAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    /// <inheritdoc/>
    public Task<HiveDto> Handle(SaveHiveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(Hive hive, SaveHiveCommand request)
    {
        if (request.HiveType.Value is { } type)
        {
            hive.HiveType = type;
            hive.IsNucleus = BeekeepingVocabulary.IsNucleusType(type);
        }

        hive.Origin = request.Origin.Value ?? hive.Origin;
        hive.Status = request.Status.Value ?? hive.Status;
        hive.QueenYear = request.QueenYear.Or(hive.QueenYear);
        hive.QueenMarkingColor = hive.QueenYear is { } year ? QueenMarking.ColorForYear(year) : null;
        hive.QueenClipped = request.QueenClipped.Value ?? hive.QueenClipped;
        hive.QueenGeneticLine = request.QueenGeneticLine.Or(hive.QueenGeneticLine);
        hive.QueenBreeder = request.QueenBreeder.Or(hive.QueenBreeder);
        hive.QueenPedigreeRef = request.QueenPedigreeRef.Or(hive.QueenPedigreeRef);
        hive.QueenStatus = request.QueenStatus.Value ?? hive.QueenStatus;
        hive.BroodFrames = request.BroodFrames.Value ?? hive.BroodFrames;
        hive.StoreFrames = request.StoreFrames.Value ?? hive.StoreFrames;
        hive.SupersCount = request.SupersCount.Value ?? hive.SupersCount;
        hive.StrengthScore = request.StrengthScore.Value ?? hive.StrengthScore;
        hive.Temperament = request.Temperament.Or(hive.Temperament);
        hive.InstalledOn = request.InstalledOn.Or(hive.InstalledOn);
        hive.Notes = request.Notes.Or(hive.Notes);
    }

    private async Task<HiveDto> HandleCoreAsync(SaveHiveCommand request, CancellationToken cancellationToken)
    {
        var hive = request.Id is { } id
            ? await hives.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.HiveNotFound()
            : new Hive { QrToken = RandomNumberGenerator.GetString(TokenAlphabet, 24) };

        if (request.ApiaryId.Value is { } apiaryId)
        {
            if (!await apiaries.AnyAsync(a => a.Id == apiaryId, cancellationToken).ConfigureAwait(false))
            {
                throw BeekeepingErrors.UnknownApiary();
            }

            hive.ApiaryId = apiaryId;
        }

        if (request.Code.Value is { } code)
        {
            var ownId = hive.Id;
            if (await hives.AnyAsync(h => h.Code == code && h.Id != ownId, cancellationToken).ConfigureAwait(false))
            {
                throw BeekeepingErrors.HiveCodeTaken();
            }

            hive.Code = code;
        }

        // Placing more supers than the hive already holds is blocked during a withdrawal period.
        if (request.SupersCount.Value is { } supers && supers > hive.SupersCount)
        {
            await guard.EnsureCanPlaceSupersAsync(hive, DateOnly.FromDateTime(clock.UtcNow), cancellationToken).ConfigureAwait(false);
        }

        Apply(hive, request);
        if (request.Id is null)
        {
            await hives.AddAsync(hive, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            hives.Update(hive);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await factory.CreateAsync(hive, cancellationToken).ConfigureAwait(false);
    }
}
