// <copyright file="ChangeProposalInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A change proposal of a supplier.</summary>
/// <param name="HeaderNote">The note on the whole proposal.</param>
/// <param name="Lines">The lines.</param>
public sealed record ChangeProposalInput(string? HeaderNote, IReadOnlyList<ChangeProposalLineInput>? Lines);
