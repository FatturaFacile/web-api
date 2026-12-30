// <copyright file="GetHiveQrSheetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Prints the QR label sheet of hives.
/// </summary>
/// <param name="ApiaryId">The apiary to print; every apiary when empty.</param>
/// <param name="HiveIds">The hives to print; every hive when empty.</param>
/// <param name="PublicBaseUrl">The public address of the API.</param>
public sealed record GetHiveQrSheetQuery(string? ApiaryId, IReadOnlyList<string> HiveIds, string PublicBaseUrl) : IRequest<BeekeepingFile>;
