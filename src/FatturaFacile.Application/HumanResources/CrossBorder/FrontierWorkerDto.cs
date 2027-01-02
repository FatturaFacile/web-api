// <copyright file="FrontierWorkerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>
/// A cross-border commuter (frontaliere) of the company.
/// </summary>
/// <param name="Id">The working time profile of the commuter.</param>
/// <param name="UserId">The user.</param>
/// <param name="IsCrossBorderCommuter">Always true.</param>
/// <param name="JobTitle">The title of the position, when the user has an employee record with one.</param>
/// <param name="Department">The department, when the employee record names one.</param>
/// <param name="HireDate">When the employee was hired.</param>
/// <param name="TerminationDate">When the employment ended.</param>
/// <param name="Name">The name of the user.</param>
/// <param name="Email">The email address of the user.</param>
public sealed record FrontierWorkerDto(
    Guid Id,
    Guid UserId,
    bool IsCrossBorderCommuter,
    string? JobTitle,
    string? Department,
    DateOnly? HireDate,
    DateOnly? TerminationDate,
    string Name,
    string Email);
