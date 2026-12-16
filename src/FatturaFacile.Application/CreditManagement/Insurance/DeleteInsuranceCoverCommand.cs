// <copyright file="DeleteInsuranceCoverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Deletes an insurance cover.</summary>
/// <param name="Id">The cover.</param>
public sealed record DeleteInsuranceCoverCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
