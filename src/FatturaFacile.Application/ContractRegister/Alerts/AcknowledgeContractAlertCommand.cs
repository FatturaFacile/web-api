// <copyright file="AcknowledgeContractAlertCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Alerts;

/// <summary>
/// Acknowledges an alert; acknowledging it again keeps it acknowledged.
/// </summary>
/// <param name="Id">The alert.</param>
public sealed record AcknowledgeContractAlertCommand(Guid Id) : ICommand<ContractAlertDto>, ITransactionalRequest;
