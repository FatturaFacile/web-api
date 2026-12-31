// <copyright file="CommunicationChannelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The configuration of a channel without its secrets.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Driver">The driver.</param>
/// <param name="IsEnabled">Whether messages may leave.</param>
/// <param name="HasCredentials">Whether credentials are stored.</param>
/// <param name="Settings">The values that are not secrets.</param>
/// <param name="SecretsSet">The names of the stored secrets.</param>
public sealed record CommunicationChannelDto(
    Guid Id,
    string Channel,
    string Driver,
    bool IsEnabled,
    bool HasCredentials,
    IReadOnlyDictionary<string, string> Settings,
    IReadOnlyList<string> SecretsSet);
