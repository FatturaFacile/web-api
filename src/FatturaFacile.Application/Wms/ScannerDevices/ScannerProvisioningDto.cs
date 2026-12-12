// <copyright file="ScannerProvisioningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// The configuration payload a terminal loads to set itself up (the Laravel "ScannerProvisioningBuilder" result).
/// </summary>
/// <param name="Driver">The vendor driver.</param>
/// <param name="Format">The payload format, such as "datawedge_set_config".</param>
/// <param name="ProfileName">The name of the profile the payload creates on the terminal.</param>
/// <param name="Filename">The file name used when the payload is downloaded.</param>
/// <param name="DeviceUid">The unique id of the terminal.</param>
/// <param name="Payload">The configuration.</param>
/// <param name="Checksum">The SHA-256 of the compact payload.</param>
/// <param name="GeneratedAt">When the payload was built.</param>
public sealed record ScannerProvisioningDto(string Driver, string Format, string ProfileName, string Filename, string DeviceUid, JsonNode Payload, string Checksum, DateTime GeneratedAt);
