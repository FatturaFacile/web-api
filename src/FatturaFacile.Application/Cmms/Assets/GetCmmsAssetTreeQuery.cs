// <copyright file="GetCmmsAssetTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Reads the nested asset hierarchy.</summary>
/// <param name="RootId">The root of the subtree.</param>
public sealed record GetCmmsAssetTreeQuery(Guid? RootId) : IRequest<IReadOnlyList<CmmsAssetTreeNodeDto>>;
