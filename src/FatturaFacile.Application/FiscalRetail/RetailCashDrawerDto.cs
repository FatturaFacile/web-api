// <copyright file="RetailCashDrawerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The movements of a session, oldest first, with the drawer summary.</summary>
/// <param name="Movements">The movements.</param>
/// <param name="Summary">The summary.</param>
public sealed record RetailCashDrawerDto(IReadOnlyList<RetailCashMovementDto> Movements, RetailDrawerSummaryDto Summary);
