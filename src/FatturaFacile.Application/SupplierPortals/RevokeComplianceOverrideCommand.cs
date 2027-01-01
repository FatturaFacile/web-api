// <copyright file="RevokeComplianceOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Ends an override at once.</summary>
/// <param name="Id">The override.</param>
/// <param name="Reason">Why.</param>
public sealed record RevokeComplianceOverrideCommand(Guid Id, string? Reason) : IRequest<ComplianceOverrideDto>;
