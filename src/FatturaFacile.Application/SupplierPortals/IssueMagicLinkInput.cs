// <copyright file="IssueMagicLinkInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of a link issue.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="Email">The recipient.</param>
public sealed record IssueMagicLinkInput(Guid SupplierId, string? Purpose, Guid? SubjectId, string? Email);
