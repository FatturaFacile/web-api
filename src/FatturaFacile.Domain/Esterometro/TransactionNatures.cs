// <copyright file="TransactionNatures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Esterometro;

/// <summary>The nature of the transaction a self-invoice integrates (Laravel "TransactionNature").</summary>
public static class TransactionNatures
{
    /// <summary>Domestic reverse charge.</summary>
    public const string DomesticRc = "DOMESTIC_RC";

    /// <summary>Services bought from a foreign supplier.</summary>
    public const string Services = "SERVICES";

    /// <summary>Goods bought from a foreign supplier.</summary>
    public const string Goods = "GOODS";

    /// <summary>Goods that are already in Italy.</summary>
    public const string GoodsInItaly = "GOODS_IN_ITALY";

    /// <summary>Regularization of an omitted or irregular invoice.</summary>
    public const string Regularization = "REGULARIZATION";

    /// <summary>Purchase from San Marino.</summary>
    public const string SanMarino = "SAN_MARINO";

    /// <summary>Splafonamento of the exporter plafond.</summary>
    public const string Splafonamento = "SPLAFONAMENTO";

    /// <summary>Self-consumption or free transfer.</summary>
    public const string SelfConsumption = "SELF_CONSUMPTION";

    /// <summary>Gets every nature.</summary>
    public static IReadOnlyList<string> All { get; } = [DomesticRc, Services, Goods, GoodsInItaly, Regularization, SanMarino, Splafonamento, SelfConsumption];
}
