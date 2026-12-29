// <copyright file="ChildcareDocumentRequirementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A form every child must return.</summary>
/// <param name="Id">The form.</param>
/// <param name="Name">The name.</param>
/// <param name="RequiresSignature">Whether a guardian signs it.</param>
/// <param name="IsMandatory">Whether it is mandatory.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareDocumentRequirementDto(Guid Id, string Name, bool RequiresSignature, bool IsMandatory, DateTime? CreatedAt, DateTime? UpdatedAt);
