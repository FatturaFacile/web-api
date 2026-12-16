// <copyright file="CreateContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Creates a draft FX derivative contract (forward outright, swap or option collar).</summary>
public sealed record CreateContractCommand : ContractFields, ICommand<ContractDto>, ITransactionalRequest;
