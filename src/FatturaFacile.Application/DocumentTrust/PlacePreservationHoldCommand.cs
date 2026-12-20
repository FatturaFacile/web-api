// <copyright file="PlacePreservationHoldCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Places a legal hold on a package, which keeps it from being disposed of.</summary>
/// <param name="PackageId">The package.</param>
/// <param name="Reason">Why the package is held.</param>
public sealed record PlacePreservationHoldCommand(Guid PackageId, string? Reason) : ICommand<PreservationHoldDto>, ITransactionalRequest;
