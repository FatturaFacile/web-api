// <copyright file="SupportUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupportBootstrap;

/// <summary>
/// The support account as the bootstrap answer shows it.
/// </summary>
/// <param name="Id">The account.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="IsActive">Whether the account is active.</param>
public sealed record SupportUserDto(Guid Id, string Name, string Email, bool IsActive);
