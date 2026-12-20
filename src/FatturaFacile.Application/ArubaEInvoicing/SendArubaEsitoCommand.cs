// <copyright file="SendArubaEsitoCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Answers a received invoice: accepts it (EC01) or refuses it (EC02).</summary>
/// <param name="Id">The received invoice.</param>
/// <param name="Esito">The answer: "EC01" or "EC02".</param>
/// <param name="Description">The reason, required for a refusal.</param>
public sealed record SendArubaEsitoCommand(Guid Id, string? Esito, string? Description) : ICommand<ArubaEsitoDto>, ITransactionalRequest;
