// <copyright file="DeleteConsignmentAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Deletes an agreement that has no lot positions.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record DeleteConsignmentAgreementCommand(
    Guid AgreementId)
    : ICommand<bool>, ITransactionalRequest;
