// <copyright file="ReversalRunFailure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A journal that could not be reversed automatically (a missing or closed period).
/// </summary>
/// <param name="JournalEntryId">The journal.</param>
/// <param name="Message">The reason.</param>
public sealed record ReversalRunFailure(Guid JournalEntryId, string Message);
