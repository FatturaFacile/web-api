// <copyright file="ExportComplianceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Generates a signed inspection package.</summary>
/// <param name="Jurisdiction">"IT" or "CH".</param>
/// <param name="From">The start.</param>
/// <param name="To">The end.</param>
/// <param name="AdministratorAccessOnly">Whether only administrator actions are listed (default).</param>
public sealed record ExportComplianceCommand(string? Jurisdiction, string? From, string? To, bool? AdministratorAccessOnly) : IRequest<CompliancePackageDto>;
