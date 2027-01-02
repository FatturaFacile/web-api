// <copyright file="ChangeProposalLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A line of a change proposal.</summary>
/// <param name="Id">The proposal line.</param>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="LineNumber">The number.</param>
/// <param name="Description">The description.</param>
/// <param name="Uom">The unit.</param>
/// <param name="Original">The values when sent.</param>
/// <param name="Proposed">The proposed values.</param>
/// <param name="Variance">The differences.</param>
/// <param name="Note">The note.</param>
public sealed record ChangeProposalLineDto(Guid Id, Guid PurchaseOrderLineId, int LineNumber, string Description, string Uom, ProposalValuesDto Original, ProposalValuesDto Proposed, ProposalVarianceDto Variance, string? Note);
