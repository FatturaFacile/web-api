// <copyright file="BatchSendResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The outcome of a batch transmission.</summary>
/// <param name="SentIds">The self-invoices the channel accepted.</param>
/// <param name="Failed">The self-invoices that could not be sent, with the reason.</param>
public sealed record BatchSendResultDto(IReadOnlyList<Guid> SentIds, IReadOnlyList<BatchSendFailureDto> Failed);
