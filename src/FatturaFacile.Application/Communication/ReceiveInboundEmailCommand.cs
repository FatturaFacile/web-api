// <copyright file="ReceiveInboundEmailCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>A call of the inbound e-mail webhook.</summary>
/// <param name="ChannelId">The e-mail channel configuration of a company.</param>
/// <param name="Body">The raw body.</param>
/// <param name="Timestamp">The "X-Timestamp" header.</param>
/// <param name="Signature">The "X-Signature" header.</param>
public sealed record ReceiveInboundEmailCommand(Guid ChannelId, ReadOnlyMemory<byte> Body, string? Timestamp, string? Signature)
    : IRequest<InboundEmailResult>;
