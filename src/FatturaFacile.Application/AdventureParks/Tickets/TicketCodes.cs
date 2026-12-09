// <copyright file="TicketCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Generates the booking codes and the public tokens of the tickets.
/// </summary>
public static class TicketCodes
{
    private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    private const string TokenAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    private const int CodeSuffixLength = 5;

    /// <summary>Generates a booking code such as "PK-260615-K7M2Q".</summary>
    /// <param name="date">The day of the slot.</param>
    /// <returns>The code.</returns>
    public static string NewBookingCode(DateOnly date) =>
        string.Create(CultureInfo.InvariantCulture, $"PK-{date:yyMMdd}-{RandomNumberGenerator.GetString(CodeAlphabet, CodeSuffixLength)}");

    /// <summary>Generates the public token of the waiver link.</summary>
    /// <returns>A random token of <see cref="Ticket.PublicTokenLength"/> letters and digits.</returns>
    public static string NewPublicToken() => RandomNumberGenerator.GetString(TokenAlphabet, Ticket.PublicTokenLength);
}
