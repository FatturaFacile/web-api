// <copyright file="TerminalCallbackResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The state of the payment after a callback.</summary>
/// <param name="Id">The payment.</param>
/// <param name="Status">The state.</param>
public sealed record TerminalCallbackResultDto(Guid Id, string Status);
