// <copyright file="RejectDocumentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of a rejection.</summary>
/// <param name="Reason">The reason.</param>
/// <param name="ReviewerNotes">Notes only the buyer sees.</param>
public sealed record RejectDocumentInput(string? Reason, string? ReviewerNotes = null);
