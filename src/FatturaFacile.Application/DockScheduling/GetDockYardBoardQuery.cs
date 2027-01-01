// <copyright file="GetDockYardBoardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get dock yard board.</summary>
public sealed record GetDockYardBoardQuery : IQuery<DockYardBoardDto>;
