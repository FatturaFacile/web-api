// <copyright file="DeleteAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Deletes an intercompany agreement.</summary>
/// <param name="Id">The agreement.</param>
public sealed record DeleteAgreementCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
