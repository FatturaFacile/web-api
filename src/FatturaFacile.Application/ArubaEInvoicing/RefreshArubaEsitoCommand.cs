// <copyright file="RefreshArubaEsitoCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the state of an answer of the buyer at Aruba.</summary>
/// <param name="Id">The answer.</param>
public sealed record RefreshArubaEsitoCommand(Guid Id) : ICommand<ArubaEsitoDto>, ITransactionalRequest;
