// <copyright file="CloseContractObligationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Closes an open obligation or milestone as done or as waived (it no longer applies); it stays on record. A closed item answers 409.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Outcome">"completed" or "waived".</param>
/// <param name="Note">The closing note, or null.</param>
public sealed record CloseContractObligationCommand(Guid Id, string Outcome, string? Note) : ICommand<ContractObligationDto>, ITransactionalRequest;
