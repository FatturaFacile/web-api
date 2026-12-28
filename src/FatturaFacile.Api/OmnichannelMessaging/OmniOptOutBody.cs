// <copyright file="OmniOptOutBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>The body of an opt-out.</summary>
/// <param name="Reason">The reason.</param>
public sealed record OmniOptOutBody(string? Reason);
