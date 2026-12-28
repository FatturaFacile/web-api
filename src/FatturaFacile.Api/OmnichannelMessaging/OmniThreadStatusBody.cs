// <copyright file="OmniThreadStatusBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>The body of a status change.</summary>
/// <param name="Status">The new state.</param>
public sealed record OmniThreadStatusBody(string? Status);
