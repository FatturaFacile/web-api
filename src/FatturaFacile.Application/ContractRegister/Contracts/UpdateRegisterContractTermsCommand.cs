// <copyright file="UpdateRegisterContractTermsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Changes the renewal and notice terms of a contract; the notice deadline follows. A term that is not sent stays as it is.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record UpdateRegisterContractTermsCommand(string Kind, Guid ContractId) : RegisterContractTerms, ICommand<RegisterContractDto>, ITransactionalRequest;
