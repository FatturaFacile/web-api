// <copyright file="DeleteRpSkillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Deletes a skill with its profiles.</summary>
/// <param name="Id">The skill.</param>
public sealed record DeleteRpSkillCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
