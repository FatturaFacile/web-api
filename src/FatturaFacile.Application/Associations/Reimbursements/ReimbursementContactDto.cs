// <copyright file="ReimbursementContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>The names of the person a reimbursement belongs to.</summary>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="CompanyName">The company name.</param>
public sealed record ReimbursementContactDto(string? FirstName, string? LastName, string? CompanyName);
