// <copyright file="GenerateCensusDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GenerateCensusDeclarationCommand"/>: a snapshot of the productive hives and nuclei of every active apiary.
/// </summary>
/// <param name="declarations">The declarations.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateCensusDeclarationCommandHandler(
    IRepository<CensusDeclaration> declarations,
    IRepository<Apiary> apiaries,
    IRepository<Hive> hives,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateCensusDeclarationCommand, CensusDeclarationDto>
{
    /// <inheritdoc/>
    public Task<CensusDeclarationDto> Handle(GenerateCensusDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly Day(int year, string monthDay) =>
        DateOnly.ParseExact(string.Create(CultureInfo.InvariantCulture, $"{year}-{monthDay}"), "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<CensusDeclarationDto> HandleCoreAsync(GenerateCensusDeclarationCommand request, CancellationToken cancellationToken)
    {
        var year = request.CensusYear!.Value;
        var country = request.Country!;
        var found = await declarations.ListAsync(d => d.CensusYear == year && d.Country == country, cancellationToken).ConfigureAwait(false);
        var existing = found.Count == 0 ? null : found[0];
        if (string.Equals(existing?.Status, "submitted", StringComparison.Ordinal))
        {
            throw BeekeepingErrors.CensusSubmitted();
        }

        var snapshot = await SnapshotAsync(country, cancellationToken).ConfigureAwait(false);
        var declaration = existing ?? new CensusDeclaration { CensusYear = year, Country = country };
        declaration.Status = "draft";
        declaration.WindowStart = Day(year, BeekeepingParameters.CensusWindowStart);
        declaration.WindowEnd = Day(year, BeekeepingParameters.CensusWindowEnd);
        declaration.TotalHives = snapshot.Sum(a => a.Hives);
        declaration.TotalNuclei = snapshot.Sum(a => a.Nuclei);
        declaration.SnapshotJson = JsonSerializer.Serialize(snapshot);
        declaration.GeneratedAt = clock.UtcNow;

        if (existing is null)
        {
            await declarations.AddAsync(declaration, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            declarations.Update(declaration);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CensusViews.Create(declaration, DateOnly.FromDateTime(clock.UtcNow));
    }

    private async Task<List<CensusApiaryDto>> SnapshotAsync(string country, CancellationToken cancellationToken)
    {
        var stands = await apiaries.ListAsync(a => a.Country == country && a.IsActive, cancellationToken).ConfigureAwait(false);
        var ids = stands.Select(a => a.Id).ToList();
        var live = await hives
            .ListAsync(h => ids.Contains(h.ApiaryId) && (h.Status == "active" || h.Status == "orphaned" || h.Status == "queenless_cell"), cancellationToken)
            .ConfigureAwait(false);
        var byApiary = live.ToLookup(h => h.ApiaryId);

        var snapshot = new List<CensusApiaryDto>();
        foreach (var stand in stands.OrderBy(a => a.Code, StringComparer.Ordinal))
        {
            var colonies = byApiary[stand.Id].ToList();
            if (colonies.Count == 0)
            {
                continue;
            }

            var nuclei = colonies.Count(h => h.IsNucleus);
            snapshot.Add(new CensusApiaryDto(
                stand.Id,
                stand.Code,
                stand.Name,
                stand.RegistryCode,
                stand.Municipality,
                stand.ProvinceCanton,
                stand.ApiaryType,
                stand.Latitude,
                stand.Longitude,
                colonies.Count - nuclei,
                nuclei));
        }

        return snapshot;
    }
}
