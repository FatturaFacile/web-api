// <copyright file="DocumentContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The document a caller provides.</summary>
/// <param name="RequirementId">The requirement.</param>
/// <param name="Reference">The reference.</param>
/// <param name="IssuedAt">Issue date.</param>
/// <param name="ExpiresAt">Expiry date.</param>
/// <param name="Notes">The notes.</param>
/// <param name="File">The file, possibly empty.</param>
/// <param name="FileName">The file name.</param>
public sealed record DocumentContent(Guid RequirementId, string? Reference, DateOnly? IssuedAt, DateOnly? ExpiresAt, string? Notes, ReadOnlyMemory<byte> File, string? FileName);
