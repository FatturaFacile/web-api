// <copyright file="DeleteF24DelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Deletes a draft or validated delegation.</summary>
/// <param name="Id">The delegation.</param>
public sealed record DeleteF24DelegationCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
