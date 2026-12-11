// <copyright file="UpdateContractObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Changes an open obligation or milestone; a closed one answers 409. A new due day or a new reminder window arms the reminder again.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record UpdateContractObligationCommand(Guid Id) : ContractObligationFields, ICommand<ContractObligationDto>, ITransactionalRequest;
