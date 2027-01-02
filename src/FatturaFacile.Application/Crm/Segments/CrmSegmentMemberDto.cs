// <copyright file="CrmSegmentMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>A contact or lead matching a segment.</summary>
/// <param name="Id">The contact or lead.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The address.</param>
/// <param name="Country">The country.</param>
public sealed record CrmSegmentMemberDto(Guid Id, string Name, string? Email, string? Country);
