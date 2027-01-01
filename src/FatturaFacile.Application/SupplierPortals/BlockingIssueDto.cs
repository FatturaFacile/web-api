// <copyright file="BlockingIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A document that stops orders and payments.</summary>
/// <param name="RequirementId">The requirement.</param>
/// <param name="Code">Its code.</param>
/// <param name="Reason">missing, rejected or expired.</param>
public sealed record BlockingIssueDto(Guid RequirementId, string Code, string Reason);
