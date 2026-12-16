// <copyright file="GetCustomerExposureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>Gets the credit exposure of a customer today.</summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetCustomerExposureQuery(Guid CustomerId) : IQuery<ExposureDto>;
