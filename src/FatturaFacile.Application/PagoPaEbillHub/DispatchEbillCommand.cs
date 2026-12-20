// <copyright file="DispatchEbillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Sends an issued invoice through the eBill hub.</summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="BillerProfileId">The biller profile; the oldest active one when not given.</param>
/// <param name="ForceFallback">Whether the fallback channel is used even when the customer is subscribed.</param>
public sealed record DispatchEbillCommand(Guid? InvoiceId, Guid? BillerProfileId, bool ForceFallback)
    : ICommand<EbillHubTransmissionDto>, ITransactionalRequest;
