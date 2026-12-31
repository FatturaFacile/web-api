// <copyright file="RecordJarringRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Jars honey of a batch and takes the packaging out of stock.
/// </summary>
/// <param name="BatchId">The batch.</param>
/// <param name="JarredOn">The jarring date.</param>
/// <param name="JarFormatG">The jar format in grams.</param>
/// <param name="JarsCount">The number of jars.</param>
/// <param name="OriginCountry">The country of origin; that of the apiary when omitted.</param>
/// <param name="WarehouseId">The packaging warehouse.</param>
/// <param name="JarProductId">The jar product.</param>
/// <param name="CapProductId">The cap product.</param>
/// <param name="LabelProductId">The label product.</param>
public sealed record RecordJarringRunCommand(
    Guid BatchId,
    DateOnly? JarredOn,
    int? JarFormatG,
    int? JarsCount,
    string? OriginCountry,
    Guid? WarehouseId,
    Guid? JarProductId,
    Guid? CapProductId,
    Guid? LabelProductId) : ICommand<JarringRunDto>;
