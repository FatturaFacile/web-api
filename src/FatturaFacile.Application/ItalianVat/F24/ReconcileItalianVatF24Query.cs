// <copyright file="ReconcileItalianVatF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Reconciles the F24 payments with the withholdings certified in the CU of a year.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record ReconcileItalianVatF24Query(int Year) : IQuery<ItalianVatF24ReconciliationDto>;
