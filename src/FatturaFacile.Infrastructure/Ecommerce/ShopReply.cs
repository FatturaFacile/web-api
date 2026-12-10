// <copyright file="ShopReply.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// The answer of a shop, read completely.
/// </summary>
/// <param name="Status">The HTTP status code.</param>
/// <param name="Body">The body.</param>
/// <param name="NextLink">The "next" page link of the Link header, when the shop sent one.</param>
internal sealed record ShopReply(int Status, string Body, string? NextLink)
{
    /// <summary>Gets a value indicating whether the status is a success (2xx).</summary>
    public bool IsSuccess => Status is >= 200 and < 300;

    /// <summary>Gets a value indicating whether the status is an error (4xx or 5xx).</summary>
    public bool IsError => Status >= 400;
}
