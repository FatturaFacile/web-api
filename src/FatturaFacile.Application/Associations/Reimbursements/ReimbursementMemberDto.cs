// <copyright file="ReimbursementMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>The person a reimbursement belongs to.</summary>
/// <param name="Id">The member.</param>
/// <param name="Contact">The names.</param>
public sealed record ReimbursementMemberDto(Guid Id, ReimbursementContactDto? Contact);
