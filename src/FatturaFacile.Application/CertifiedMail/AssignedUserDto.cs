// <copyright file="AssignedUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The person in charge of a message.
/// </summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
public sealed record AssignedUserDto(Guid Id, string? Name);
