// <copyright file="OmniReplyBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>The body of a reply.</summary>
/// <param name="Body">The text.</param>
public sealed record OmniReplyBody(string? Body);
