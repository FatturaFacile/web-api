// <copyright file="SystemAccountingTemplates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The global system templates (causali contabili) for the Swiss and Italian prima nota (Laravel "AccountingTemplateSeeder"). The
/// accounts are placeholders the user binds to an account of the chart, so one template serves the Swiss (OR/FER) and the Italian
/// (OIC) chart. Names and descriptions are given in Italian, German, French and English.
/// </summary>
public static class SystemAccountingTemplates
{
    /// <summary>
    /// Gets the system templates by code.
    /// </summary>
    public static IReadOnlyList<AccountingTemplateValues> All { get; } =
    [
        Define(
            "PAYROLL_ALLOCATION",
            "payroll",
            AccountingTemplateRules.DefaultLedgerType,
            Text("Giroconto stipendi", "Lohnbuchung", "Écriture des salaires", "Payroll allocation"),
            Text("Registra il costo del personale a fronte del debito verso dipendenti.", "Verbucht den Personalaufwand gegen die Verbindlichkeit gegenüber Mitarbeitenden.", "Enregistre la charge de personnel contre la dette envers les employés.", "Books the salary expense against the amount owed to employees."),
            Parameters(withRate: false, "salary_expense", "payroll_payable"),
            [Line("$salary_expense", AccountingTemplateRules.Debit, AccountingTemplateRules.NetAmount), Line("$payroll_payable", AccountingTemplateRules.Credit, AccountingTemplateRules.NetAmount)]),
        Define(
            "INTEREST_INCOME",
            "interest",
            AccountingTemplateRules.DefaultLedgerType,
            Text("Rilevazione interessi attivi", "Zinserträge", "Intérêts créditeurs", "Interest income"),
            Text("Interessi attivi maturati sul conto bancario o su un credito.", "Aufgelaufene Zinserträge auf Bankkonto oder Forderung.", "Intérêts créditeurs courus sur compte bancaire ou créance.", "Interest earned on a bank account or a receivable."),
            Parameters(withRate: false, "bank_account", "interest_income"),
            [Line("$bank_account", AccountingTemplateRules.Debit, AccountingTemplateRules.NetAmount), Line("$interest_income", AccountingTemplateRules.Credit, AccountingTemplateRules.NetAmount)]),
        Define(
            "INTEREST_EXPENSE",
            "interest",
            AccountingTemplateRules.DefaultLedgerType,
            Text("Rilevazione interessi passivi", "Zinsaufwände", "Intérêts débiteurs", "Interest expense"),
            Text("Interessi passivi addebitati dalla banca o dal finanziatore.", "Von Bank oder Kreditgeber belastete Zinsaufwände.", "Intérêts débiteurs facturés par la banque ou le prêteur.", "Interest charged by the bank or lender."),
            Parameters(withRate: false, "interest_expense", "bank_account"),
            [Line("$interest_expense", AccountingTemplateRules.Debit, AccountingTemplateRules.NetAmount), Line("$bank_account", AccountingTemplateRules.Credit, AccountingTemplateRules.NetAmount)]),
        Define(
            "SELF_INVOICE",
            "self_invoice",
            AccountingTemplateRules.DefaultLedgerType,
            Text("Autofattura", "Eigenbeleg", "Auto-facturation", "Self-invoice"),
            Text("Integrazione o autofattura con IVA a credito e a debito (reverse charge).", "Eigenbeleg mit Vorsteuer und Umsatzsteuer (Reverse Charge).", "Auto-facturation avec TVA déductible et due (autoliquidation).", "Self-invoice with input and output VAT (reverse charge)."),
            Parameters(withRate: true, "expense", "input_vat", "output_vat", "counterparty"),
            [
                Line("$expense", AccountingTemplateRules.Debit, AccountingTemplateRules.NetAmount),
                Line("$input_vat", AccountingTemplateRules.Debit, AccountingTemplateRules.TaxAmount),
                Line("$counterparty", AccountingTemplateRules.Credit, AccountingTemplateRules.NetAmount),
                Line("$output_vat", AccountingTemplateRules.Credit, AccountingTemplateRules.TaxAmount),
            ]),
        Define(
            "ADVANCE_REVERSAL",
            "advance",
            AccountingTemplateRules.DefaultLedgerType,
            Text("Storno anticipi", "Anzahlungsbereinigung", "Extourne des acomptes", "Advance payment reversal"),
            Text("Storna un anticipo ricevuto a fronte del credito verso il cliente.", "Bereinigt eine erhaltene Anzahlung gegen die Kundenforderung.", "Extourne un acompte reçu contre la créance client.", "Clears a received advance against the customer receivable."),
            Parameters(withRate: false, "advances_received", "receivable"),
            [Line("$advances_received", AccountingTemplateRules.Debit, AccountingTemplateRules.NetAmount), Line("$receivable", AccountingTemplateRules.Credit, AccountingTemplateRules.NetAmount)]),
        Define(
            "EXPENSE_WITH_VAT",
            "expense",
            AccountingTemplateRules.DefaultLedgerType,
            Text("Costo con IVA", "Aufwand mit MWST", "Charge avec TVA", "Expense with VAT"),
            Text("Costo imponibile, IVA a credito e debito verso fornitore.", "Nettoaufwand, Vorsteuer und Verbindlichkeit.", "Charge nette, TVA déductible et dette fournisseur.", "Net expense, input VAT and the supplier payable."),
            Parameters(withRate: true, "expense", "input_vat", "payable"),
            [
                Line("$expense", AccountingTemplateRules.Debit, AccountingTemplateRules.NetAmount),
                Line("$input_vat", AccountingTemplateRules.Debit, AccountingTemplateRules.TaxAmount),
                Line("$payable", AccountingTemplateRules.Credit, AccountingTemplateRules.GrossAmount),
            ]),
        Define(
            "REVENUE_WITH_VAT",
            "revenue",
            AccountingTemplateRules.DefaultLedgerType,
            Text("Ricavo con IVA", "Ertrag mit MWST", "Produit avec TVA", "Revenue with VAT"),
            Text("Credito verso cliente, ricavo imponibile e IVA a debito.", "Kundenforderung, Nettoertrag und Umsatzsteuer.", "Créance client, produit net et TVA due.", "Customer receivable, net revenue and output VAT."),
            Parameters(withRate: true, "receivable", "revenue", "output_vat"),
            [
                Line("$receivable", AccountingTemplateRules.Debit, AccountingTemplateRules.GrossAmount),
                Line("$revenue", AccountingTemplateRules.Credit, AccountingTemplateRules.NetAmount),
                Line("$output_vat", AccountingTemplateRules.Credit, AccountingTemplateRules.TaxAmount),
            ]),
        Define(
            "TAX_PROVISION",
            "tax",
            "tax",
            Text("Accantonamento imposte (libro fiscale)", "Steuerrückstellung (Steuerbuch)", "Provision fiscale (livre fiscal)", "Tax provision (tax book)"),
            Text("Accantonamento per imposte nel libro fiscale (02).", "Steuerrückstellung im Steuerbuch (02).", "Provision pour impôts dans le livre fiscal (02).", "Provision for taxes in the tax book (02)."),
            Parameters(withRate: false, "tax_expense", "tax_provision"),
            [Line("$tax_expense", AccountingTemplateRules.Debit, AccountingTemplateRules.NetAmount), Line("$tax_provision", AccountingTemplateRules.Credit, AccountingTemplateRules.NetAmount)]),
    ];

    private static Dictionary<string, string> Text(string it, string de, string fr, string en) => new(StringComparer.Ordinal)
    {
        ["it"] = it,
        ["de"] = de,
        ["fr"] = fr,
        ["en"] = en,
    };

    private static List<AccountingTemplateParameter> Parameters(bool withRate, params string[] accountKeys)
    {
        var parameters = new List<AccountingTemplateParameter> { new("amount", AccountingTemplateRules.AmountParameter) };
        if (withRate)
        {
            parameters.Add(new AccountingTemplateParameter("tax_rate", AccountingTemplateRules.RateParameter));
        }

        parameters.AddRange(accountKeys.Select(key => new AccountingTemplateParameter(key, AccountingTemplateRules.AccountParameter)));
        return parameters;
    }

    private static AccountingTemplateLine Line(string account, string side, string amount) => new(account, side, amount);

    private static AccountingTemplateValues Define(
        string code,
        string category,
        string ledgerType,
        Dictionary<string, string> names,
        Dictionary<string, string> descriptions,
        List<AccountingTemplateParameter> parameters,
        List<AccountingTemplateLine> lines) =>
        new(
            code,
            category,
            AccountingTemplateRules.DefaultJournalType,
            ledgerType,
            names,
            descriptions.ToDictionary(pair => pair.Key, pair => (string?)pair.Value, StringComparer.Ordinal),
            parameters,
            lines,
            IsActive: true);
}
