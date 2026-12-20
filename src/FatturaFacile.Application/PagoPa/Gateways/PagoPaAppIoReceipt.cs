// <copyright file="PagoPaAppIoReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>What the App IO answered when a message was sent.</summary>
/// <param name="MessageId">The identifier of the message.</param>
/// <param name="SentAt">When it was sent.</param>
public sealed record PagoPaAppIoReceipt(string MessageId, DateTime SentAt);
