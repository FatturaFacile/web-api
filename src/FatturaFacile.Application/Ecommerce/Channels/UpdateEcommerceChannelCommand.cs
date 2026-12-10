// <copyright file="UpdateEcommerceChannelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Changes the sent fields of a channel; credentials and settings are merged over the stored ones.
/// </summary>
/// <param name="Id">The channel.</param>
public sealed record UpdateEcommerceChannelCommand(Guid Id) : EcommerceChannelFields, ICommand<EcommerceChannelDto>, ITransactionalRequest;
