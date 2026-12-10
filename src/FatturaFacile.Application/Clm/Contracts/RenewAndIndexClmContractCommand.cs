// <copyright file="RenewAndIndexClmContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Renews a contract for a new term and indexes its value.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="NewEndDate">The end of the new term; the renewal term of the contract is added to the current end when absent.</param>
/// <param name="IndexationPercentage">The percentage to apply; the stored one or the latest published index when absent.</param>
public sealed record RenewAndIndexClmContractCommand(Guid Id, DateOnly? NewEndDate, decimal? IndexationPercentage)
    : ICommand<ClmContractDto>, ITransactionalRequest;
