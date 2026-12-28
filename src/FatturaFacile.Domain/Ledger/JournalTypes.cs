// <copyright file="JournalTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The journal types, the ledger types and the source document types the journal knows (Laravel "journal_entries.journal_type",
/// "ledger_type" and "source_document_type").
/// </summary>
public static class JournalTypes
{
    /// <summary>
    /// The maximum length of a journal type and of a ledger type.
    /// </summary>
    public const int ClassifierMaxLength = 30;

    /// <summary>
    /// The maximum length of the entry number.
    /// </summary>
    public const int EntryNumberMaxLength = 100;

    /// <summary>
    /// The maximum length of the description of a journal.
    /// </summary>
    public const int DescriptionMaxLength = 500;

    /// <summary>
    /// The maximum length of the description of a line.
    /// </summary>
    public const int LineDescriptionMaxLength = 255;

    /// <summary>
    /// The maximum length of a source document type.
    /// </summary>
    public const int SourceTypeMaxLength = 50;

    /// <summary>
    /// The ordinary journal.
    /// </summary>
    public const string Standard = "standard";

    /// <summary>
    /// The reversal (storno) of another journal.
    /// </summary>
    public const string Reversing = "reversing";

    /// <summary>
    /// The opening entry of a fiscal year.
    /// </summary>
    public const string Opening = "opening";

    /// <summary>
    /// A journal posted by a recurring template.
    /// </summary>
    public const string Recurring = "recurring";

    /// <summary>
    /// An adjusting journal.
    /// </summary>
    public const string Adjusting = "adjusting";

    /// <summary>
    /// The year-end closing entry (only the fiscal year closing writes it).
    /// </summary>
    public const string Closing = "closing";

    /// <summary>
    /// The statutory book.
    /// </summary>
    public const string StatutoryLedger = "statutory";

    /// <summary>
    /// The tax book.
    /// </summary>
    public const string TaxLedger = "tax";

    /// <summary>
    /// The international (IFRS) book.
    /// </summary>
    public const string IfrsLedger = "ifrs";

    /// <summary>
    /// The management book.
    /// </summary>
    public const string ManagementLedger = "management";

    /// <summary>
    /// The source of the year-end closing entry of the statutory book.
    /// </summary>
    public const string YearEndClosingSource = "year_end_closing";

    /// <summary>
    /// The source of the opening entry of the statutory book.
    /// </summary>
    public const string OpeningBalanceSource = "opening_balance";

    /// <summary>
    /// The source of the entry a recurring journal posts.
    /// </summary>
    public const string RecurringJournalSource = "gl_recurring_journal";

    /// <summary>
    /// The source of the entry an accounting template posts.
    /// </summary>
    public const string AccountingTemplateSource = "accounting_template";

    /// <summary>
    /// The source of an exchange revaluation entry.
    /// </summary>
    public const string FxRevaluationSource = "gl_fx_revaluation";

    /// <summary>
    /// The source of the entry of an accrual or deferral (rateo or risconto).
    /// </summary>
    public const string AccrualSource = "gl_accrual";

    /// <summary>
    /// The source of the entry of a closed payroll run.
    /// </summary>
    public const string PayrollRunSource = "payroll_run";

    /// <summary>
    /// The source of the entry of the accounting figures of an Italian payroll month.
    /// </summary>
    public const string ItalianPayrollPeriodSource = "italian_payroll_period";

    /// <summary>
    /// The source of the entry of a VAT settlement.
    /// </summary>
    public const string VatSettlementSource = "vat_settlement";

    /// <summary>
    /// The source of the entry of the payment of a VAT settlement.
    /// </summary>
    public const string VatSettlementPaymentSource = "vat_settlement_payment";

    /// <summary>
    /// The source of the entry of the payment of a withholding settlement.
    /// </summary>
    public const string WithholdingSettlementPaymentSource = "withholding_settlement_payment";

    /// <summary>
    /// The source of the entry of an ENASARCO principal statement.
    /// </summary>
    public const string EnasarcoPrincipalStatementSource = "enasarco_principal_statement";

    /// <summary>
    /// The Z closure of a till shift.
    /// </summary>
    public const string PosSessionSource = "pos_session";

    /// <summary>
    /// The source of the entry of a posted sales invoice.
    /// </summary>
    public const string SalesInvoiceSource = "sales_invoice";

    /// <summary>
    /// The source of the entry of a posted sales credit note.
    /// </summary>
    public const string CreditNoteSource = "credit_note";

    /// <summary>
    /// The source of the entry of a received supplier invoice.
    /// </summary>
    public const string VendorInvoiceSource = "vendor_invoice";

    /// <summary>
    /// The source of the entry of a received supplier credit note.
    /// </summary>
    public const string VendorCreditNoteSource = "vendor_credit_note";

    /// <summary>
    /// The source of the entry of a customer receipt.
    /// </summary>
    public const string CustomerPaymentSource = "customer_payment";

    /// <summary>
    /// The source of the entry of a supplier payment run.
    /// </summary>
    public const string SupplierPaymentSource = "supplier_payment";

    /// <summary>
    /// The source of the entry of a bank statement line that pays no invoice (a bank fee, interest, a tax payment...).
    /// </summary>
    public const string BankStatementSource = "bank_statement";

    /// <summary>
    /// The source of the accrual entry of a commission statement.
    /// </summary>
    public const string CommissionStatementSource = "commission_statement";

    /// <summary>
    /// The source of the adjusting entry of the bad debt provision.
    /// </summary>
    public const string BadDebtProvisionSource = "receivable_provision";

    /// <summary>
    /// The source of the accrual entry of a GR/IR closing.
    /// </summary>
    public const string GrIrClosingSource = "grir_period_closing";

    /// <summary>
    /// The source of the accrual entry of a goods receipt.
    /// </summary>
    public const string GoodsReceiptSource = "goods_receipt";

    /// <summary>
    /// The source of the entry that reconciles the inventory accounts with the valuation of a closed inventory period.
    /// </summary>
    public const string InventoryPeriodClosingSource = "inventory_period_closing";

    /// <summary>
    /// The source of the entry that revalues the stock on hand of an item after a change of its valuation method; the source document is
    /// the inventory revaluation.
    /// </summary>
    public const string InventoryRevaluationSource = "inventory_revaluation";

    /// <summary>
    /// The source of the entry of goods returned to the supplier.
    /// </summary>
    public const string PurchaseReturnSource = "purchase_return";

    /// <summary>
    /// The source of the commitment of an approved purchase order, booked in the management ledger.
    /// </summary>
    public const string PurchaseOrderSource = "purchase_order";

    /// <summary>
    /// The source of the entry of a posted landed cost.
    /// </summary>
    public const string LandedCostSource = "landed_cost";

    /// <summary>
    /// The source of the cost reclassification entry of a supplier invoice.
    /// </summary>
    public const string PassiveInvoiceReclassificationSource = "vendor_invoice_reclassification";

    /// <summary>
    /// The source of the depreciation entry of a fixed asset year.
    /// </summary>
    public const string FixedAssetDepreciationSource = "fixed_asset_depreciation";

    /// <summary>
    /// The source of the settlement entry of a finalised VAT return.
    /// </summary>
    public const string VatReturnSource = "vat_return";

    /// <summary>
    /// The source of the entry that moves the revenue of a subscription invoice (or credit note) to the deferred revenue; the source
    /// document is the invoice.
    /// </summary>
    public const string SubscriptionDeferralSource = "subscription_deferral";

    /// <summary>
    /// The source of the monthly entry that recognizes the deferred revenue of the subscriptions (one per month).
    /// </summary>
    public const string SubscriptionRevenueSource = "subscription_revenue";

    /// <summary>
    /// The source of the entry of a deposit received by a down-payment chain (money in, deposits received); the source document is the deposit.
    /// </summary>
    public const string DownPaymentDepositSource = "down_payment_deposit";

    /// <summary>
    /// The source of the entry that imputes a held deposit to the price of its order; the source document is the deposit.
    /// </summary>
    public const string DownPaymentDepositImputationSource = "down_payment_deposit_imputation";

    /// <summary>
    /// The source of the entry that forfeits a held deposit on breach; the source document is the deposit.
    /// </summary>
    public const string DownPaymentDepositForfeitureSource = "down_payment_deposit_forfeiture";

    /// <summary>
    /// The source of the entry that refunds a held deposit, single or double; the source document is the deposit.
    /// </summary>
    public const string DownPaymentDepositRefundSource = "down_payment_deposit_refund";

    /// <summary>
    /// The source of the entries migrated from the legacy desktop general ledger rows (the source document identifier is the
    /// identifier of the legacy entry).
    /// </summary>
    public const string LegacyGeneralLedgerSource = "legacy_general_ledger";

    /// <summary>
    /// The source of the entry of a supplier rebate accrual run (the accrued rebate against the rebate income); the source document is the
    /// run.
    /// </summary>
    public const string RebateAccrualSource = "rebate_accrual";

    /// <summary>
    /// The source of the entry that sets a supplier rebate off against an open payable of the supplier (the payable against the accrued
    /// rebate and the VAT); the source document is the settlement.
    /// </summary>
    public const string RebateSetOffSource = "rebate_set_off";

    /// <summary>
    /// The source of the entry of an internal transfer between two bank accounts; the source document is the treasury movement.
    /// </summary>
    public const string TreasuryTransferSource = "treasury_transfer";

    /// <summary>
    /// The source of the entry of a bank fee, interest income or interest expense; the source document is the treasury movement.
    /// The type of the movement ("bank_fee", "interest_income", "interest_expense") follows the prefix.
    /// </summary>
    public const string TreasuryChargeSourcePrefix = "treasury_";

    /// <summary>
    /// The source of the entry of a receipt or a payment of a cash register; the source document is the cash movement.
    /// </summary>
    public const string TreasuryCashMovementSource = "treasury_cash_movement";

    /// <summary>
    /// The source of the entry that books the surplus or shortage found when a cash register is closed; the source document is the
    /// closing.
    /// </summary>
    public const string TreasuryCashDifferenceSource = "treasury_cash_difference";

    /// <summary>
    /// The source of the entry of the commission a bank charges on an unpaid Ri.Ba. receipt; the source document is the receipt.
    /// </summary>
    public const string TreasuryRibaUnpaidFeeSource = "riba_unpaid_fee";

    /// <summary>
    /// The unrealised exchange difference of a foreign currency bank account.
    /// </summary>
    public const string TreasuryFxRevaluationSource = "treasury_fx_revaluation";

    /// <summary>
    /// The source of the entry of the period-end revaluation of the foreign currency positions; the source document is the revaluation.
    /// </summary>
    public const string CurrencyFxRevaluationSource = "currency_fx_revaluation";

    /// <summary>
    /// The source of the entry of the fee a bank charges on a returned direct debit; the source document is the debit.
    /// </summary>
    public const string SddReturnFeeSource = "sdd_return_fee";

    /// <summary>
    /// The source of the entry of the registration of a cheque or bill of exchange in the portfolio; the source document is the effect.
    /// </summary>
    public const string PortfolioRegistrationSource = "portfolio_effect_registration";

    /// <summary>The source of the entry of the endorsement of an effect to a supplier.</summary>
    public const string PortfolioEndorsementSource = "portfolio_effect_endorsement";

    /// <summary>The source of the entry that closes the risk of an endorsed effect collected by the supplier.</summary>
    public const string PortfolioEndorsedCollectionSource = "portfolio_effect_endorsed_collection";

    /// <summary>The source of the entry of a collection or payment of an effect.</summary>
    public const string PortfolioSettlementSource = "portfolio_effect_settlement";

    /// <summary>The source of the entry of the money received after an unpaid or protest.</summary>
    public const string PortfolioRecoverySource = "portfolio_effect_recovery";

    /// <summary>The source of the entry of a renewal.</summary>
    public const string PortfolioRenewalSource = "portfolio_effect_renewal";

    /// <summary>The source of the entry of a recall.</summary>
    public const string PortfolioRecallSource = "portfolio_effect_recall";

    /// <summary>The source of the entry of an unpaid return.</summary>
    public const string PortfolioUnpaidSource = "portfolio_effect_unpaid";

    /// <summary>The source of the entry of a protest.</summary>
    public const string PortfolioProtestSource = "portfolio_effect_protest";

    /// <summary>The source of the entry of the presentation of a list to the bank; the source document is the list.</summary>
    public const string PortfolioPresentationSource = "portfolio_list_presentation";

    /// <summary>The source of the entry of a maturity of a list; the source document is the first item it collects.</summary>
    public const string PortfolioListSettlementSource = "portfolio_list_settlement";

    /// <summary>
    /// Gets the journal types a user may choose.
    /// </summary>
    public static IReadOnlyList<string> Manual { get; } = [Standard, Reversing, Opening, Recurring, Adjusting];

    /// <summary>
    /// Gets the ledger types a user may choose.
    /// </summary>
    public static IReadOnlyList<string> Ledgers { get; } = [StatutoryLedger, TaxLedger, IfrsLedger, ManagementLedger];

    /// <summary>
    /// Gets the source document types the documents of other modules write: a manual journal cannot claim them.
    /// </summary>
    public static IReadOnlyList<string> SystemSources { get; } =
    [
        "sales_invoice", "credit_note", "vendor_invoice", "vendor_credit_note", "customer_payment", "supplier_payment",
        "treasury_payment_line", "treasury_collection", "payroll_run", ItalianPayrollPeriodSource, CommissionStatementSource, BadDebtProvisionSource,
        GrIrClosingSource, LandedCostSource, PassiveInvoiceReclassificationSource, GoodsReceiptSource, PurchaseReturnSource,
        FixedAssetDepreciationSource, VatReturnSource, InventoryPeriodClosingSource, InventoryRevaluationSource, SubscriptionDeferralSource, SubscriptionRevenueSource,
        DownPaymentDepositSource, DownPaymentDepositImputationSource, DownPaymentDepositForfeitureSource, DownPaymentDepositRefundSource,
        RebateAccrualSource, RebateSetOffSource, TreasuryTransferSource, TreasuryChargeSourcePrefix + "bank_fee",
        TreasuryChargeSourcePrefix + "interest_income", TreasuryChargeSourcePrefix + "interest_expense", TreasuryCashMovementSource,
        TreasuryCashDifferenceSource, TreasuryRibaUnpaidFeeSource, TreasuryFxRevaluationSource, CurrencyFxRevaluationSource, SddReturnFeeSource,
        PortfolioRegistrationSource, AccountingTemplateSource, PosSessionSource,
    ];
}
