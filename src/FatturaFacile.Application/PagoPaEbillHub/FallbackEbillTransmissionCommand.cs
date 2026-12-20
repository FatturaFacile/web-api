// <copyright file="FallbackEbillTransmissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Sends the invoice of a transmission through the fallback channel of its biller profile.</summary>
/// <param name="Id">The transmission.</param>
public sealed record FallbackEbillTransmissionCommand(Guid Id) : ICommand<EbillHubTransmissionDto>, ITransactionalRequest;
