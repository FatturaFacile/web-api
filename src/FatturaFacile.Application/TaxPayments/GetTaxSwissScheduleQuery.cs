// <copyright file="GetTaxSwissScheduleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Gets a Swiss installment plan with its issues.</summary>
/// <param name="Id">The plan.</param>
public sealed record GetTaxSwissScheduleQuery(Guid Id) : IQuery<TaxSwissScheduleDetailDto>;
