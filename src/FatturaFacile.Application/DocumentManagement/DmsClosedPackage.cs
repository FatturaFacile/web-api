// <copyright file="DmsClosedPackage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A preservation package that was closed and sealed with a hash.</summary>
/// <param name="Id">The package.</param>
/// <param name="Hash">The hash of the closed package.</param>
/// <param name="ClosedAt">When the package was closed.</param>
public sealed record DmsClosedPackage(Guid Id, string Hash, DateTime ClosedAt);
