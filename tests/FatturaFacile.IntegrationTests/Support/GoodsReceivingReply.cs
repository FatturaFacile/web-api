// <copyright file="GoodsReceivingReply.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The answer of a goods receiving endpoint: the status, the problem code of a failure and the "data" of a JSON success.
/// </summary>
/// <param name="Status">The HTTP status.</param>
/// <param name="Code">The problem code of a failure, "ok" for a success.</param>
/// <param name="Body">The "data" of a JSON success, undefined otherwise.</param>
public sealed record GoodsReceivingReply(HttpStatusCode Status, string Code, JsonElement Body);
