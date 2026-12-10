// <copyright file="UpdatePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// Changes the redaction mode, vault TTL, detectors, human review rules, zero data retention and regions (Laravel
/// "PolicyController@update").
/// </summary>
/// <param name="Fields">The fields that were sent.</param>
public sealed record UpdatePolicyCommand(PolicyFields Fields) : ICommand<PolicyDto>, ITransactionalRequest;
