// <copyright file="AssociationFeeOverrides.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Common;

/// <summary>What a member of the staff chooses when assigning a fee.</summary>
/// <param name="CourseId">The course the fee belongs to.</param>
/// <param name="PayerContactId">Who pays; <see langword="null"/> for the member or the guardian of a minor.</param>
/// <param name="ApplyFamilyDiscount">Whether the family discount applies.</param>
public sealed record AssociationFeeOverrides(Guid? CourseId = null, Guid? PayerContactId = null, bool ApplyFamilyDiscount = true);
