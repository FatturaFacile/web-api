// <copyright file="PackagingCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The packaging types a packer can choose: the carton-type master of the company, completed by the default catalogue for the
/// codes the company has not defined itself (Laravel "PackagingCatalog"). A type of the master wins over the default of the same
/// code; the entries marked as not cartonizable (pallets) are never proposed by the cartonization.
/// </summary>
/// <param name="cartons">The carton types.</param>
public sealed class PackagingCatalog(IRepository<CartonType> cartons)
{
    /// <summary>The source of a carton type of the company.</summary>
    public const string MasterSource = "master";

    /// <summary>The source of an entry of the default catalogue.</summary>
    public const string DefaultSource = "default";

    private static readonly PackagingType[] Defaults =
    [
        Default("BOX-S", "BOX-S", 25m, 20m, 10m, 0.15m, cartonizable: true),
        Default("BOX-M", "BOX-M", 40m, 30m, 20m, 0.30m, cartonizable: true),
        Default("BOX-L", "BOX-L", 60m, 40m, 40m, 0.55m, cartonizable: true),
        Default("ENVELOPE", "ENVELOPE", 35m, 25m, 3m, 0.05m, cartonizable: true),
        Default("PALLET", "PALLET", 120m, 80m, 150m, 25m, cartonizable: false),
    ];

    /// <summary>Lists the active packaging types by code.</summary>
    /// <param name="cartonizableOnly">Whether to leave out the types the automatic proposal never uses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The types, ordered by code.</returns>
    public async Task<IReadOnlyList<PackagingType>> AllAsync(bool cartonizableOnly, CancellationToken cancellationToken)
    {
        var types = Defaults.ToDictionary(t => t.Code, StringComparer.Ordinal);
        foreach (var carton in await cartons.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false))
        {
            types[carton.Code] = FromRecord(carton);
        }

        return [.. types.Values.Where(t => !cartonizableOnly || t.Cartonizable).OrderBy(t => t.Code, StringComparer.Ordinal)];
    }

    /// <summary>Finds a type by code, including a master type that was deactivated since it was used.</summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The type, or null.</returns>
    public Task<PackagingType?> FindAsync(string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return FindCoreAsync(code, cancellationToken);
    }

    private static PackagingType Default(string code, string name, decimal length, decimal width, decimal height, decimal tare, bool cartonizable) =>
        new(code, name, length, width, height, tare, MaxWeightKg: null, UnitCost: null, DefaultSource, cartonizable);

    private static PackagingType FromRecord(CartonType carton) =>
        new(carton.Code, carton.Name, carton.LengthCm, carton.WidthCm, carton.HeightCm, carton.TareWeightKg, carton.MaxWeightKg, carton.UnitCost, MasterSource, Cartonizable: true);

    private async Task<PackagingType?> FindCoreAsync(string code, CancellationToken cancellationToken)
    {
        var record = (await cartons.ListAsync(c => c.Code == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return record is not null ? FromRecord(record) : Defaults.FirstOrDefault(t => string.Equals(t.Code, code, StringComparison.Ordinal));
    }
}
