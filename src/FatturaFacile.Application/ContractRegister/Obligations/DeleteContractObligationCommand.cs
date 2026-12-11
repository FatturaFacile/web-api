// <copyright file="DeleteContractObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Deletes an open obligation or milestone that was entered by mistake (a soft delete); a closed one stays on record and answers 409.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record DeleteContractObligationCommand(Guid Id) : ICommand<Unit>;
