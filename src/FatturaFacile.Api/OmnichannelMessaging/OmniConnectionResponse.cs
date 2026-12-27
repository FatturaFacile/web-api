// <copyright file="OmniConnectionResponse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>The outcome of a connection test.</summary>
/// <param name="Ok">Whether the provider accepted.</param>
/// <param name="Message">The localized message.</param>
public sealed record OmniConnectionResponse(bool Ok, string Message);
