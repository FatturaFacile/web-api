// <copyright file="UpdateQmcNcrDetailsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Changes the details and the editable fields of an open non-conformity.</summary>
public sealed record UpdateQmcNcrDetailsCommand : NcrFields, ICommand<QmcNcrDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }
}
