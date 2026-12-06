// <copyright file="SeededPassiveInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A received document written straight into the database, with the identifiers of its lines.
/// </summary>
/// <param name="Id">The document identifier.</param>
/// <param name="LineIds">The line identifiers, in order.</param>
public sealed record SeededPassiveInvoice(Guid Id, IReadOnlyList<Guid> LineIds);
