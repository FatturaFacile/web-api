// <copyright file="UpdateEcommerceChannelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Validates <see cref="UpdateEcommerceChannelCommand"/>.
/// </summary>
/// <param name="hosts">The check of the hosts the server may call.</param>
public sealed class UpdateEcommerceChannelCommandValidator(IOutboundHostChecker hosts)
    : EcommerceChannelFieldsValidator<UpdateEcommerceChannelCommand>(isCreate: false, hosts);
