// <copyright file="OaiEventsBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>The body of a callback binding.</summary>
/// <param name="Events">The events, every event of the country when omitted.</param>
public sealed record OaiEventsBody(IReadOnlyList<string>? Events);
