// <copyright file="DeleteShareCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Withdraws a share.</summary>
/// <param name="Id">The share.</param>
public sealed record DeleteShareCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
