// <copyright file="DeleteInsurancePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>Deletes a credit insurance policy that has no cover.</summary>
/// <param name="Id">The policy.</param>
public sealed record DeleteInsurancePolicyCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
