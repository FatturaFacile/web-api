// <copyright file="ArubaEsitoState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The state of an answer of the buyer at Aruba.</summary>
/// <param name="Status">The state, see <see cref="Domain.ArubaEInvoicing.ArubaEsitoStatuses"/>.</param>
/// <param name="ErrorCode">The code of the error.</param>
/// <param name="ErrorDescription">The description of the error.</param>
public sealed record ArubaEsitoState(string Status, string? ErrorCode, string? ErrorDescription);
