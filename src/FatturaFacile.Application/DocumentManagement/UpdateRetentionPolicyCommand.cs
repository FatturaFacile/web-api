// <copyright file="UpdateRetentionPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Changes a retention policy (owners and administrators); every field is sent again.</summary>
/// <param name="Id">The policy.</param>
/// <param name="Name">The name.</param>
/// <param name="DocumentType">The type of document the policy covers; none covers every type.</param>
/// <param name="RetentionMonths">How many months the documents are kept.</param>
/// <param name="Action">What happens when the time is over: archive or delete.</param>
/// <param name="IsActive">Whether the policy is in force; empty keeps the value.</param>
public sealed record UpdateRetentionPolicyCommand(Guid Id, string? Name, string? DocumentType, int? RetentionMonths, string? Action, bool? IsActive)
    : ICommand<DmsRetentionPolicyDto>, ITransactionalRequest;
