// <copyright file="PosReceiptTerminalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The till printed on a receipt or report.</summary>
/// <param name="Id">The till.</param>
/// <param name="TerminalCode">Its code.</param>
/// <param name="Name">Its name.</param>
/// <param name="Jurisdiction">Its jurisdiction.</param>
public sealed record PosReceiptTerminalDto(Guid Id, string TerminalCode, string Name, string Jurisdiction);
