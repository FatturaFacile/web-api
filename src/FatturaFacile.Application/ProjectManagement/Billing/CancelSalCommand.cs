// <copyright file="CancelSalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Cancels a SAL certificate that was not invoiced; its progress and advance recoupment are released.</summary>
public sealed record CancelSalCommand : ICommand<SalCertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the certificate.</summary>
    public Guid SalId { get; init; }

    /// <summary>Gets the reason, kept in the notes of the certificate.</summary>
    public Optional<string?> Reason { get; init; }
}
