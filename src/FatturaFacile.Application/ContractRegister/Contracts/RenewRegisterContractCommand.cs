// <copyright file="RenewRegisterContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Extends a contract by its renewal term or up to a chosen date; the renewal is recorded and the notice given is cleared.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="NewEndDate">The new end date; the end date plus the renewal term when null.</param>
public sealed record RenewRegisterContractCommand(string Kind, Guid ContractId, Optional<DateOnly?> NewEndDate) : ICommand<RegisterContractDto>, ITransactionalRequest;
