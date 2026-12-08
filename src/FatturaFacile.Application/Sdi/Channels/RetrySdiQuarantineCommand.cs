// <copyright file="RetrySdiQuarantineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Reads a quarantined message again. Owners and administrators only.
/// </summary>
/// <param name="Id">The inbound log.</param>
public sealed record RetrySdiQuarantineCommand(Guid Id) : IRequest<SdiInboundLogDto>;
