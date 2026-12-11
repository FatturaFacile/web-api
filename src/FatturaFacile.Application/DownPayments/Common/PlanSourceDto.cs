// <copyright file="PlanSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The source document of a plan preview.
/// </summary>
/// <param name="Type">The kind of source.</param>
/// <param name="Id">The source document.</param>
/// <param name="Number">The number of the source document.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
public sealed record PlanSourceDto(string Type, Guid Id, string? Number, Guid CustomerId, string? CustomerName, string Currency, string Jurisdiction);
