// <copyright file="ImportSedaResponseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Imports a mandate acceptance report (pain.012), or records one answer by hand.</summary>
public sealed record ImportSedaResponseCommand : ICommand<SedaResponseDto>, ITransactionalRequest
{
    /// <summary>Gets the report file.</summary>
    public TreasuryUpload? File { get; init; }

    /// <summary>Gets the request answered by hand.</summary>
    public Optional<Guid?> MessageId { get; init; }

    /// <summary>Gets a value indicating whether the bank accepted it.</summary>
    public Optional<bool?> Accepted { get; init; }

    /// <summary>Gets the reason code.</summary>
    public Optional<string?> Code { get; init; }
}
