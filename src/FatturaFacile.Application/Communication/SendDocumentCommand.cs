// <copyright file="SendDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Sends an invoice or a quote on a channel.</summary>
/// <param name="Input">The document.</param>
public sealed record SendDocumentCommand(DocumentSendInput Input) : ICommand<DeliveryLogDto>;
