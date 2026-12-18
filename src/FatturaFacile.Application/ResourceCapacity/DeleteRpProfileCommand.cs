// <copyright file="DeleteRpProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Deletes a skill profile.</summary>
/// <param name="Id">The profile.</param>
public sealed record DeleteRpProfileCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
