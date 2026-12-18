// <copyright file="DeleteRpAllocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Deletes an allocation and gives its hours back: the overload flags of the other bookings and the snapshots follow.</summary>
/// <param name="Id">The allocation.</param>
public sealed record DeleteRpAllocationCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
