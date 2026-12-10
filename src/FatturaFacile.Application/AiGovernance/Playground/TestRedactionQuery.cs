// <copyright file="TestRedactionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Playground;

/// <summary>
/// The sandbox of the data protection officer: shows what the gateway would do with a text (the personal data it finds, the
/// placeholders, the route it would take and whether a human review would follow) without calling any model, storing a vault entry
/// or writing to the register (Laravel "PlaygroundController@testRedaction"). The text is never stored or logged.
/// </summary>
/// <param name="Text">The text.</param>
/// <param name="DataSensitivityClass">The class of the data; internal when it is missing.</param>
/// <param name="FeatureCode">The feature; the copilot when it is missing.</param>
/// <param name="RedactionMode">The mode; the one of the policy when it is missing.</param>
/// <param name="ActionCategory">The action category; the one of the feature when it is missing.</param>
public sealed record TestRedactionQuery(string? Text, string? DataSensitivityClass, string? FeatureCode, string? RedactionMode, string? ActionCategory) : IQuery<RedactionPreviewDto>;
