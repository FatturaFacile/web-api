// <copyright file="LedgerTemplateFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds small chart account templates for the general ledger tests.
/// </summary>
public static class LedgerTemplateFixtures
{
    /// <summary>
    /// The texts of the sample template.
    /// </summary>
    public const string Texts = /*lang=json,strict*/ """{"it":{"name":"Piano","subtitle":"Sotto","statutory_reference":"CO"},"en":{"name":"Plan"}}""";

    /// <summary>
    /// The nodes of the sample template: a header "1" with a postable child "10".
    /// </summary>
    public const string Nodes = /*lang=json,strict*/ """[{"code":"1","names":{"it":"Attivo","en":"Assets"},"descriptions":{"it":"Descrizione"},"type":"asset","normal_balance":"debit","parent_code":null,"is_postable":false,"reporting_class":null,"open_items_enabled":false,"allowed_currencies":["CHF","EUR"],"statutory_code":"A1"},{"code":"10","names":{"en":"Cash"},"type":"asset","normal_balance":"debit","parent_code":"1","is_postable":true,"reporting_class":"cash","reconciliation_type":"cash","open_items_enabled":true}]""";

    /// <summary>
    /// The default mappings of the sample template: one valid mapping, a duplicate of it and one with an unknown source account.
    /// </summary>
    public const string Mappings = /*lang=json,strict*/ """[{"source_code":"10","target_code":"22.02","target_name":"Cassa","target_standard":"it_general_ledger","mapping_type":"direct","is_bidirectional":true,"allocation_percentage":"100.0000"},{"source_code":"10","target_code":"22.02","target_standard":"it_general_ledger"},{"source_code":"99","target_code":"x","target_standard":"it_general_ledger"}]""";

    /// <summary>
    /// Creates the sample template with the given key.
    /// </summary>
    /// <param name="key">The template key.</param>
    /// <param name="isActive">Whether the template is active.</param>
    /// <returns>The template.</returns>
    public static ChartAccountTemplate Create(string key = ChartTemplateKeys.SwissSme, bool isActive = true)
    {
        var template = new ChartAccountTemplate(key);
        template.Refresh(key, "CH", "CHF", Texts, Nodes, Mappings, isActive);
        return template;
    }
}
