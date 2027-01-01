// <copyright file="GetRtiMovementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One movement.</summary>
public sealed record GetRtiMovementQuery(Guid Id) : IQuery<RtiMovementDto>;
