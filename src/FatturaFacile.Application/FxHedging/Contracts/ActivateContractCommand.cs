// <copyright file="ActivateContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Activates a draft contract; a hedge needs the description of the hedged item.</summary>
/// <param name="Id">The contract.</param>
public sealed record ActivateContractCommand(Guid Id) : ICommand<ContractDto>, ITransactionalRequest;
