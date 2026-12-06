// <copyright file="CreateProcurementApprovalMatrixCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Validates the creation of a procurement approval matrix.
/// </summary>
/// <param name="memberships">The memberships of the tenants.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class CreateProcurementApprovalMatrixCommandValidator(IRepository<TenantMembership> memberships, ITenantProvider tenants)
    : ApprovalMatrixValidator<CreateProcurementApprovalMatrixCommand>(c => c.Input, memberships, tenants, procurement: true);
