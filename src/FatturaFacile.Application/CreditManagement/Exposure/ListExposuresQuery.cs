// <copyright file="ListExposuresQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>Lists the credit exposure of every customer with open receivables, the highest first.</summary>
/// <param name="OverLimitOnly">Whether to keep only the customers above their credit limit.</param>
public sealed record ListExposuresQuery(bool OverLimitOnly) : IQuery<IReadOnlyList<ExposureDto>>;
