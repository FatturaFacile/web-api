// <copyright file="ChildcareFamilyChildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A child as its guardian sees it.</summary>
/// <param name="Id">The child.</param>
/// <param name="ReferenceCode">The reference code.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
public sealed record ChildcareFamilyChildDto(Guid Id, string ReferenceCode, string FirstName, string LastName);
