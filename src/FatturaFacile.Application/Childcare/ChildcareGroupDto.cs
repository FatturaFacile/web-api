// <copyright file="ChildcareGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A group.</summary>
/// <param name="Id">The group.</param>
/// <param name="Name">The name.</param>
/// <param name="Capacity">The capacity; 0 means no limit.</param>
/// <param name="ActiveChildren">The active children it holds.</param>
/// <param name="PlacesLeft">The places left, null without limit.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareGroupDto(Guid Id, string Name, int Capacity, int? ActiveChildren, int? PlacesLeft, DateTime? CreatedAt, DateTime? UpdatedAt);
