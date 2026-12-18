// <copyright file="OwnCertificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>An own certification.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="IssueDate">The day it was issued.</param>
/// <param name="ExpiryDate">The day it expires.</param>
/// <param name="Status">The status.</param>
public sealed record OwnCertificationDto(Guid Id, string Code, string Name, DateOnly? IssueDate, DateOnly? ExpiryDate, string Status);
