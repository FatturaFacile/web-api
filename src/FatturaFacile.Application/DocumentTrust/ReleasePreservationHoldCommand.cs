// <copyright file="ReleasePreservationHoldCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Releases the legal hold of a package.</summary>
/// <param name="PackageId">The package.</param>
public sealed record ReleasePreservationHoldCommand(Guid PackageId) : ICommand<PreservationHoldReleaseDto>, ITransactionalRequest;
