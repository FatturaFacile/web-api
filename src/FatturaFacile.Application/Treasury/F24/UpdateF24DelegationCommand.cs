// <copyright file="UpdateF24DelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Replaces the data of a draft or validated delegation.</summary>
/// <param name="Id">The delegation.</param>
/// <param name="Input">The new data.</param>
public sealed record UpdateF24DelegationCommand(Guid Id, F24DelegationInput Input) : ICommand<F24DelegationDto>, ITransactionalRequest;
