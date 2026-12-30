// <copyright file="DeclaredUserSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The "X-User-Id" header of the web client. Without it a "user_id" query parameter states who is calling; with it the
/// parameter is free for the list filters.
/// </summary>
public static class DeclaredUserSupport
{
    /// <summary>Declares the signed-in user of a client.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="client">The signed-in client.</param>
    /// <param name="email">The address of that user.</param>
    /// <returns>A task.</returns>
    public static Task DeclareUserAsync(this ApiFactory factory, HttpClient client, string email)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(client);
        return DeclareCoreAsync(factory, client, email);
    }

    private static async Task DeclareCoreAsync(ApiFactory factory, HttpClient client, string email)
    {
        var id = await factory.InGlobalScopeAsync(db => db.Users.Where(u => u.Email == email).Select(u => u.Id).SingleAsync());
        client.DefaultRequestHeaders.Add("X-User-Id", id.ToString());
    }
}
