// <copyright file="CrossDockQuantityInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The quantity of one line, received or matched to the outbound side.
/// </summary>
/// <param name="LineId">The line.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record CrossDockQuantityInput(Optional<Guid?> LineId, Optional<decimal?> Quantity);
