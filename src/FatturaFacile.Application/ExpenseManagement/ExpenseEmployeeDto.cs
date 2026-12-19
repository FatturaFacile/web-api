// <copyright file="ExpenseEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An employee as the client offers or shows one.</summary>
/// <param name="Id">The identifier of the user.</param>
/// <param name="Name">The name.</param>
public sealed record ExpenseEmployeeDto(Guid Id, string Name);
