// <copyright file="RecordDropshipmentDeliveryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Records the delivery notice of the supplier of a dropshipment.
/// </summary>
/// <param name="Id">The dropshipment.</param>
/// <param name="Delivery">The validated delivery notice.</param>
public sealed record RecordDropshipmentDeliveryCommand(Guid Id, DropshipDeliveryInput Delivery) : ICommand<DropshipmentDto>, ITransactionalRequest;
