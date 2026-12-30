// <copyright file="ScheduleSftpInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The SFTP settings of a request.</summary>
/// <param name="Host">The host.</param>
/// <param name="Port">The port.</param>
/// <param name="Username">The user.</param>
/// <param name="Password">The password.</param>
/// <param name="PrivateKey">The private key.</param>
/// <param name="Path">The remote directory.</param>
public sealed record ScheduleSftpInput(string? Host, int? Port, string? Username, string? Password, string? PrivateKey, string? Path);
