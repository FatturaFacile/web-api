// <copyright file="ListCrmDiscountThresholdsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Lists the thresholds from the lowest discount, or reads one.</summary>
/// <param name="Id">The threshold to read.</param>
public sealed record ListCrmDiscountThresholdsQuery(Guid? Id = null) : IQuery<IReadOnlyList<CrmDiscountThresholdDto>>;
