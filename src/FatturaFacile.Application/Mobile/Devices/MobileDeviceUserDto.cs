// <copyright file="MobileDeviceUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// The owner of a device in the administrator listing (Laravel "user:id,name,email").
/// </summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The e-mail address.</param>
public sealed record MobileDeviceUserDto(Guid Id, string Name, string Email);
