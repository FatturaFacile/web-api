// <copyright file="SeededAgentInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An invoice seeded for the commission ledger tests.
/// </summary>
/// <param name="Id">The invoice.</param>
/// <param name="Number">The number.</param>
/// <param name="Items">The lines in the order they were given.</param>
public sealed record SeededAgentInvoice(Guid Id, string Number, IReadOnlyList<Guid> Items);
