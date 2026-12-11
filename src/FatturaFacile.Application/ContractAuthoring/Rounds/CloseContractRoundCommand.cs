// <copyright file="CloseContractRoundCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Rounds;

/// <summary>
/// Closes an open negotiation round with an outcome.
/// </summary>
/// <param name="Id">The round.</param>
/// <param name="Outcome">How the round ended: agreed, countered, rejected or withdrawn.</param>
/// <param name="Summary">The closing summary, or null to keep the opening one.</param>
public sealed record CloseContractRoundCommand(Guid Id, string? Outcome, string? Summary) : ICommand<ContractRoundDto>, ITransactionalRequest;
