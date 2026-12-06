// <copyright file="SalesReturnContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// The customer summary shown on a sales return.
/// </summary>
/// <param name="Id">The contact identifier.</param>
/// <param name="Name">The company name, else the full name of the person.</param>
public sealed record SalesReturnContactDto(Guid Id, string Name);
