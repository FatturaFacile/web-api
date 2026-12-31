// <copyright file="CancelCustomsCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Withdraws a valid certificate.</summary>
public sealed record CancelCustomsCertificateCommand : ICommand<CustomsCertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the certificate.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets why.</summary>
    public Optional<string?> Reason { get; init; }
}
