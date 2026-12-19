// <copyright file="DeclinePublicSigningCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A recipient declines to sign, with a reason; the envelope ends declined.</summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Reason">The reason (3 to 1000 characters).</param>
/// <param name="Ip">The network address of the visitor.</param>
/// <param name="UserAgent">The browser of the visitor.</param>
public sealed record DeclinePublicSigningCommand(string? Token, string? Reason, string? Ip, string? UserAgent) : ICommand<Unit>;
