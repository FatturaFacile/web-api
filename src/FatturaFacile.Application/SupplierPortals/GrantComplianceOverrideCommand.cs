// <copyright file="GrantComplianceOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lifts the compliance block of a supplier for a limited time.</summary>
/// <param name="Input">The override.</param>
public sealed record GrantComplianceOverrideCommand(ComplianceOverrideInput Input) : IRequest<ComplianceOverrideDto>;
