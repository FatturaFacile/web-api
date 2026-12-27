// <copyright file="DispatchOmniMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Sends an approved template about an invoice, quote, appointment, ticket, sales order or contact.</summary>
/// <param name="Input">The message.</param>
/// <param name="PublicBase">The public address of the API, for the document and payment links.</param>
public sealed record DispatchOmniMessageCommand(DispatchOmniMessageInput? Input, Uri PublicBase) : ICommand<OmniMessageDto>;
