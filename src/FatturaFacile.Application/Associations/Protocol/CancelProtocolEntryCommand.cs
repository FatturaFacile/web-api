// <copyright file="CancelProtocolEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Cancels a protocol entry with a reason; the number stays used.</summary>
/// <param name="Id">The entry.</param>
/// <param name="Reason">Why.</param>
public sealed record CancelProtocolEntryCommand(Guid Id, string? Reason) : IRequest<ProtocolEntryDto>;
