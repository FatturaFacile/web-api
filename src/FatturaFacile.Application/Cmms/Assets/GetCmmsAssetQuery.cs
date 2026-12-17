// <copyright file="GetCmmsAssetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Reads an asset.</summary>
/// <param name="Id">The asset.</param>
public sealed record GetCmmsAssetQuery(Guid Id) : IRequest<CmmsAssetDto>;
