// <copyright file="OaiReceiptResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A receipt after a write, with the night queue window of the tax agency at that instant.</summary>
/// <param name="Receipt">The receipt.</param>
/// <param name="QueueWindow">The window.</param>
public sealed record OaiReceiptResultDto(OaiReceiptDto Receipt, OaiQueueWindowDto QueueWindow);
