// <copyright file="ListWithholdingTaxTariffsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Summarises the withholding tax tariffs of the company by canton and validity date.</summary>
public sealed record ListWithholdingTaxTariffsQuery : IQuery<IReadOnlyList<PayrollTariffSummaryDto>>;
