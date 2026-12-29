// <copyright file="ChildcareChildFeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The fee plan of a child.</summary>
/// <param name="Id">The assignment.</param>
/// <param name="ChildId">The child.</param>
/// <param name="FeePlanId">The fee plan.</param>
/// <param name="ValidFrom">First day.</param>
/// <param name="ValidTo">Last day.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareChildFeeDto(Guid Id, Guid ChildId, Guid FeePlanId, DateOnly ValidFrom, DateOnly? ValidTo, DateTime? CreatedAt, DateTime? UpdatedAt);
