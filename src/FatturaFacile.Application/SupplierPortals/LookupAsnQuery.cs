// <copyright file="LookupAsnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Finds a notice by SSCC, notice number or delivery note number.
/// </summary>
/// <param name="Code">The scanned or typed code.</param>
public sealed record LookupAsnQuery(
    string? Code) : IRequest<ReceivingInfoDto>;
