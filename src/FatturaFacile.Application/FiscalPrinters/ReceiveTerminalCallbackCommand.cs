// <copyright file="ReceiveTerminalCallbackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The result a terminal gateway pushes, authenticated by its signature.</summary>
/// <param name="Id">The payment.</param>
/// <param name="Body">The raw body.</param>
/// <param name="Signature">The "X-Signature" header.</param>
/// <param name="Timestamp">The "X-Timestamp" header.</param>
public sealed record ReceiveTerminalCallbackCommand(Guid Id, ReadOnlyMemory<byte> Body, string? Signature, string? Timestamp) : IRequest<TerminalCallbackResultDto>;
