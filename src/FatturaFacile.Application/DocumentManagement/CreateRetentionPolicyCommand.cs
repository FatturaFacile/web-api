// <copyright file="CreateRetentionPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Creates a retention policy (owners and administrators).</summary>
/// <param name="Name">The name.</param>
/// <param name="DocumentType">The type of document the policy covers; none covers every type.</param>
/// <param name="RetentionMonths">How many months the documents are kept.</param>
/// <param name="Action">What happens when the time is over: archive or delete.</param>
/// <param name="IsActive">Whether the policy is in force; empty means yes.</param>
public sealed record CreateRetentionPolicyCommand(string? Name, string? DocumentType, int? RetentionMonths, string? Action, bool? IsActive)
    : ICommand<DmsRetentionPolicyDto>, ITransactionalRequest;
