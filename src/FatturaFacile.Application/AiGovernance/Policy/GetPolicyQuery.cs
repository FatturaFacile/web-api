// <copyright file="GetPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// Reads the AI governance and PII redaction settings of the company (Laravel "PolicyController@show"). A company that never opened
/// the settings gets the safe defaults: strict redaction, human review for accounting, tax and HR, CH and EU only.
/// </summary>
public sealed record GetPolicyQuery : IQuery<PolicyDto>;
