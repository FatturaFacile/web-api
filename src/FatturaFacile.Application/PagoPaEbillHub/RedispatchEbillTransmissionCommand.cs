// <copyright file="RedispatchEbillTransmissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Sends the invoice of a rejected, failed or cancelled transmission again, as a new transmission.</summary>
/// <param name="Id">The transmission.</param>
public sealed record RedispatchEbillTransmissionCommand(Guid Id) : ICommand<EbillHubTransmissionDto>, ITransactionalRequest;
