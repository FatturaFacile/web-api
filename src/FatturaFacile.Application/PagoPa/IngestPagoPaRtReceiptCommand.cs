// <copyright file="IngestPagoPaRtReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Takes in a telematic receipt (RT) of a configuration; a receipt that was taken in before is returned as it is.</summary>
/// <param name="ConfigId">The configuration of the creditor.</param>
/// <param name="Format">"xml" or "json"; guessed from the payload when not given.</param>
/// <param name="Payload">The receipt.</param>
public sealed record IngestPagoPaRtReceiptCommand(Guid? ConfigId, string? Format, string? Payload) : ICommand<PagoPaRtReceiptDto>, ITransactionalRequest;
