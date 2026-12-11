// <copyright file="LinkedDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// An advance invoice the final invoice references in the XML (DatiFattureCollegate).
/// </summary>
/// <param name="IdDocumento">The number of the advance invoice.</param>
/// <param name="Data">The date of the advance invoice.</param>
/// <param name="RiferimentoNumeroLinea">The line of the final invoice that deducts it.</param>
/// <param name="NumItem">The line of the advance invoice that is deducted.</param>
public sealed record LinkedDocumentDto(string IdDocumento, DateOnly Data, int RiferimentoNumeroLinea, int NumItem);
