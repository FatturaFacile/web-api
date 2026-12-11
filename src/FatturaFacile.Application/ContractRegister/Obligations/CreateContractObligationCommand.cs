// <copyright file="CreateContractObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Adds an obligation or milestone to a contract that is in force or being prepared. A contract that was terminated or closed
/// takes no new items.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record CreateContractObligationCommand(string Kind, Guid ContractId) : ContractObligationFields, ICommand<ContractObligationDto>, ITransactionalRequest;
