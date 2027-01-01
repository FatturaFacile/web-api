// <copyright file="GrantPoOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Grants an override.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Actions">The stages.</param>
/// <param name="Reason">The justification.</param>
/// <param name="ValidUntil">The last valid day.</param>
public sealed record GrantPoOverrideCommand(Guid SupplierId, IReadOnlyList<string>? Actions, string? Reason, DateOnly? ValidUntil) : IRequest<PoOverrideDto>;
