// <copyright file="FeeInstalmentAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeInstalments;

/// <summary>The fee an instalment belongs to.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MemberId">The member.</param>
/// <param name="PayerContactId">Who pays.</param>
/// <param name="CourseId">The course.</param>
/// <param name="Description">The description.</param>
/// <param name="Status">The status of the fee.</param>
public sealed record FeeInstalmentAssignmentDto(Guid Id, Guid MemberId, Guid PayerContactId, Guid? CourseId, string Description, string Status);
