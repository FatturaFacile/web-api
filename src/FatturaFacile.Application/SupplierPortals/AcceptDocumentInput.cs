// <copyright file="AcceptDocumentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Body of an accepted document: what the reviewer read on it.</summary>
/// <param name="Reference">The reference.</param>
/// <param name="IssuedAt">The issue date.</param>
/// <param name="ExpiresAt">The expiry date.</param>
/// <param name="ReviewerNotes">Notes only the buyer sees.</param>
public sealed record AcceptDocumentInput(string? Reference, DateOnly? IssuedAt, DateOnly? ExpiresAt, string? ReviewerNotes = null);
