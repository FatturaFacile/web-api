// <copyright file="ReopenF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Returns a rejected delegation to the draft state.</summary>
/// <param name="Id">The delegation.</param>
public sealed record ReopenF24Command(Guid Id) : ICommand<F24DelegationDto>, ITransactionalRequest;
