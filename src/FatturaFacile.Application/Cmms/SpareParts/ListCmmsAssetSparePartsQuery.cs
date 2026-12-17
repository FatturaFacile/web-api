// <copyright file="ListCmmsAssetSparePartsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Lists the bill of materials of an asset.</summary>
/// <param name="AssetId">The asset.</param>
public sealed record ListCmmsAssetSparePartsQuery(Guid AssetId) : IRequest<IReadOnlyList<CmmsSparePartDto>>;
