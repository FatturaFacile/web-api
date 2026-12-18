// <copyright file="SubmitSalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Sends a draft SAL certificate to the customer for approval.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="SalId">The certificate.</param>
public sealed record SubmitSalCommand(Guid ProjectId, Guid SalId) : ICommand<SalCertificateDto>, ITransactionalRequest;
