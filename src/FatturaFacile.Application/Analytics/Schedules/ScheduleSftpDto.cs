// <copyright file="ScheduleSftpDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The SFTP settings of a schedule, without the secrets.</summary>
/// <param name="Host">The host.</param>
/// <param name="Port">The port.</param>
/// <param name="Username">The user.</param>
/// <param name="Path">The remote directory.</param>
/// <param name="SecretSet">Whether a password or key is stored.</param>
public sealed record ScheduleSftpDto(string Host, int Port, string Username, string Path, bool SecretSet);
