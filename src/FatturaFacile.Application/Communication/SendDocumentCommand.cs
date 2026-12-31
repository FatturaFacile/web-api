// <copyright file="SendDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Sends an invoice, a quote or a delivery note on a channel.</summary>
/// <param name="Input">The document.</param>
public sealed record SendDocumentCommand(DocumentSendInput Input) : ICommand<DeliveryLogDto>;
