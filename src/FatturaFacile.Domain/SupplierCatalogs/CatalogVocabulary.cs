// <copyright file="CatalogVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>Stable codes of the supplier catalog module.</summary>
public static class CatalogVocabulary
{
    /// <summary>The format auto value.</summary>
    public const string FormatAuto = "auto";

    /// <summary>The format bme cat12 value.</summary>
    public const string FormatBmeCat12 = "bmecat_12";

    /// <summary>The format bme cat2005 value.</summary>
    public const string FormatBmeCat2005 = "bmecat_2005";

    /// <summary>The format metel value.</summary>
    public const string FormatMetel = "metel";

    /// <summary>The format metel discount value.</summary>
    public const string FormatMetelDiscount = "metel_discount";

    /// <summary>The format eldas value.</summary>
    public const string FormatEldas = "eldas";

    /// <summary>The format datanorm4 value.</summary>
    public const string FormatDatanorm4 = "datanorm_4";

    /// <summary>The format datanorm5 value.</summary>
    public const string FormatDatanorm5 = "datanorm_5";

    /// <summary>The format csv value.</summary>
    public const string FormatCsv = "csv_custom";

    /// <summary>The import pending value.</summary>
    public const string ImportPending = "pending";

    /// <summary>The import validating value.</summary>
    public const string ImportValidating = "validating";

    /// <summary>The import parsing value.</summary>
    public const string ImportParsing = "parsing";

    /// <summary>The import analyzing value.</summary>
    public const string ImportAnalyzing = "diff_analyzing";

    /// <summary>The import completed value.</summary>
    public const string ImportCompleted = "completed";

    /// <summary>The import failed value.</summary>
    public const string ImportFailed = "failed";

    /// <summary>The rule family value.</summary>
    public const string RuleFamily = "family";

    /// <summary>The rule manufacturer value.</summary>
    public const string RuleManufacturer = "manufacturer";

    /// <summary>The rule merchandise group value.</summary>
    public const string RuleMerchandiseGroup = "merchandise_group";

    /// <summary>The strategy lowest cost value.</summary>
    public const string StrategyLowestCost = "lowest_cost";

    /// <summary>The strategy lowest landed cost value.</summary>
    public const string StrategyLowestLandedCost = "lowest_landed_cost";

    /// <summary>The strategy fastest value.</summary>
    public const string StrategyFastest = "fastest";

    /// <summary>The strategy single supplier value.</summary>
    public const string StrategySingleSupplier = "single_supplier";

    /// <summary>The strategy manual value.</summary>
    public const string StrategyManual = "manual";

    /// <summary>The margin mode margin value.</summary>
    public const string MarginModeMargin = "margin";

    /// <summary>The margin mode amount value.</summary>
    public const string MarginModeAmount = "amount";

    /// <summary>The preferential none value.</summary>
    public const string PreferentialNone = "none";

    /// <summary>The preferential claimed value.</summary>
    public const string PreferentialClaimed = "claimed";

    /// <summary>The preferential certified value.</summary>
    public const string PreferentialCertified = "certified";

    /// <summary>The document eur1 value.</summary>
    public const string DocumentEur1 = "eur1";

    /// <summary>The document rex value.</summary>
    public const string DocumentRex = "rex_declaration";

    /// <summary>The document approved exporter value.</summary>
    public const string DocumentApprovedExporter = "approved_exporter";

    /// <summary>The document active value.</summary>
    public const string DocumentActive = "active";

    /// <summary>The document revoked value.</summary>
    public const string DocumentRevoked = "revoked";

    /// <summary>The discontinued value.</summary>
    public const string Discontinued = "discontinued";

    /// <summary>Gets the import formats.</summary>
    public static IReadOnlyList<string> ImportFormats { get; } = [FormatAuto, FormatBmeCat12, FormatBmeCat2005, FormatMetel, FormatMetelDiscount, FormatEldas, FormatDatanorm4, FormatDatanorm5, FormatCsv];

    /// <summary>Gets the import statuses.</summary>
    public static IReadOnlyList<string> ImportStatuses { get; } = [ImportPending, ImportValidating, ImportParsing, ImportAnalyzing, ImportCompleted, ImportFailed];

    /// <summary>Gets the discount rule types.</summary>
    public static IReadOnlyList<string> RuleTypes { get; } = [RuleFamily, RuleManufacturer, RuleMerchandiseGroup];

    /// <summary>Gets the comparison strategies.</summary>
    public static IReadOnlyList<string> Strategies { get; } = [StrategyLowestCost, StrategyLowestLandedCost, StrategyFastest, StrategySingleSupplier, StrategyManual];

    /// <summary>Gets the preferential statuses.</summary>
    public static IReadOnlyList<string> PreferentialStatuses { get; } = [PreferentialNone, PreferentialClaimed, PreferentialCertified];

    /// <summary>Gets the origin document types.</summary>
    public static IReadOnlyList<string> DocumentTypes { get; } = [DocumentEur1, DocumentRex, DocumentApprovedExporter];

    /// <summary>Gets the price units.</summary>
    public static IReadOnlyList<int> PriceUnits { get; } = [1, 10, 100, 1000];
}
