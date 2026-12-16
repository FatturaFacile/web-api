// <copyright file="ExpireContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Marks an open contract whose maturity date has passed as expired.</summary>
/// <param name="Id">The contract.</param>
public sealed record ExpireContractCommand(Guid Id) : ICommand<ContractDto>, ITransactionalRequest;
