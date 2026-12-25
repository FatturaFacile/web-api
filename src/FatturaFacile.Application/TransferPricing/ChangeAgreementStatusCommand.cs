// <copyright file="ChangeAgreementStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Activates or suspends an agreement.</summary>
/// <param name="Id">The agreement.</param>
/// <param name="Status">The new status.</param>
public sealed record ChangeAgreementStatusCommand(Guid Id, string Status) : ICommand<AgreementDto>, ITransactionalRequest;
