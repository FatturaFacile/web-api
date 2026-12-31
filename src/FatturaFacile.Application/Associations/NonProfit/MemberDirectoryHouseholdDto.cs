// <copyright file="MemberDirectoryHouseholdDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>The household of a person of the directory.</summary>
/// <param name="Id">The household.</param>
/// <param name="Name">The name of the household.</param>
/// <param name="IsHead">Whether the person heads it.</param>
public sealed record MemberDirectoryHouseholdDto(Guid Id, string Name, bool IsHead);
