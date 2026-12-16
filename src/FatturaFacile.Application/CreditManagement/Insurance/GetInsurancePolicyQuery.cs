// <copyright file="GetInsurancePolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Gets a credit insurance policy.</summary>
/// <param name="Id">The policy.</param>
public sealed record GetInsurancePolicyQuery(Guid Id) : IQuery<InsurancePolicyDto>;
