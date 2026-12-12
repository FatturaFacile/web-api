// <copyright file="CreateF24DelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Creates a draft delegation.</summary>
/// <param name="Input">The delegation.</param>
public sealed record CreateF24DelegationCommand(F24DelegationInput Input) : ICommand<F24DelegationDto>, ITransactionalRequest;
