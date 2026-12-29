// <copyright file="CalculateNetSalaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Estimates a net salary; nothing is stored.</summary>
/// <param name="Input">The input.</param>
public sealed record CalculateNetSalaryQuery(NetSalaryInput Input) : IRequest<NetSalaryDto>;
