// <copyright file="GenerateRmaLabelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Authorizations;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Books the prepaid return label of an approved return ("POST /api/v1/rma-engine/rmas/{id}/label", Laravel "GenerateReturnLabelCommand").
/// </summary>
public sealed record GenerateRmaLabelCommand : ICommand<RmaAuthorizationDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the carrier of the label.</summary>
    public Optional<string?> CarrierCode { get; init; }
}
