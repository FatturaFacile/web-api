// <copyright file="PublicContractSignerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// A signer as the signing page shows it: the name, the position and whether the signer signed; never the e-mail address.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Position">The position in the order.</param>
/// <param name="Status">The state: pending, notified, signed or declined.</param>
public sealed record PublicContractSignerDto(string Name, int Position, string Status);
