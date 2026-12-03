<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Presets;

use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Enums\ProviderType;

/**
 * The built-in import profiles for the card issuers, acquirers and fintechs of the Swiss and Italian market: Viseca, Cornercard, Swisscard, TWINT
 * Acquiring, Nexi, American Express, PayPal, Stripe, Wise Business and Revolut Business (each with the export header names of the provider in German,
 * Italian, French and English separated by `|`). They are system presets (read only): a company clones one and adjusts it. The column names follow the
 * providers' published exports and must be checked against a real export of the company before the first import (the clone is the place to fix them).
 */
final class PresetCatalog
{
    /** Header names of the common statement fields in the four languages of the product. */
    private const string DATE = 'Datum|Date|Data|Date de transaction|Transaktionsdatum|Data operazione';

    /**
     * @return list<array{code: string, name: string, provider_type: ProviderType, file_format: FileFormat, parser_config: array<string, mixed>, rules: list<string>}>
     */
    public static function all(): array
    {
        $rules = ['bank_fees', 'invoice_reference', 'customer_code', 'fx_difference'];

        return [
            [
                'code' => 'VISECA', 'name' => 'Viseca', 'provider_type' => ProviderType::CREDIT_CARD, 'file_format' => FileFormat::CSV, 'rules' => $rules,
                'parser_config' => self::config(
                    delimiter: ';', date: 'dd.MM.yyyy', decimal: '.', thousands: "'", invert: true,
                    columns: [
                        'booking_date' => 'Buchungsdatum|Booking date|Date de comptabilisation|Data di contabilizzazione|'.self::DATE,
                        'value_date' => 'Valuta|Value date|Date de valeur|Data valuta',
                        'description' => 'Beschreibung|Buchungstext|Description|Descrizione|Libellé',
                        'amount' => 'Betrag|Amount|Importo|Montant',
                        'currency' => 'Währung|Currency|Divisa|Devise',
                        'reference' => 'Referenz|Reference|Riferimento|Référence',
                        'original_amount' => 'Originalbetrag|Original amount|Importo originale|Montant d\'origine',
                        'original_currency' => 'Originalwährung|Original currency|Divisa originale|Devise d\'origine',
                        'exchange_rate' => 'Kurs|Exchange rate|Tasso di cambio|Taux de change',
                    ],
                ),
            ],
            [
                'code' => 'CORNERCARD', 'name' => 'Cornercard', 'provider_type' => ProviderType::CREDIT_CARD, 'file_format' => FileFormat::CSV, 'rules' => $rules,
                'parser_config' => self::config(
                    delimiter: ';', date: 'dd.MM.yyyy', decimal: '.', thousands: "'", invert: true,
                    columns: [
                        'booking_date' => 'Buchungsdatum|Posting date|Date de comptabilisation|Data di registrazione|'.self::DATE,
                        'value_date' => 'Valutadatum|Value date|Date de valeur|Data valuta',
                        'description' => 'Verwendungszweck|Beschreibung|Description|Descrizione|Libellé',
                        'amount' => 'Betrag CHF|Betrag|Amount|Importo|Montant',
                        'currency' => 'Währung|Currency|Divisa|Devise',
                        'reference' => 'Referenz|Reference|Riferimento|Référence',
                        'original_amount' => 'Betrag Fremdwährung|Foreign amount|Importo in valuta|Montant en devise',
                        'original_currency' => 'Fremdwährung|Foreign currency|Valuta estera|Devise étrangère',
                    ],
                ),
            ],
            [
                'code' => 'SWISSCARD', 'name' => 'Swisscard', 'provider_type' => ProviderType::CREDIT_CARD, 'file_format' => FileFormat::CSV, 'rules' => $rules,
                'parser_config' => self::config(
                    delimiter: ',', date: 'dd.MM.yyyy', decimal: '.', thousands: "'", mode: 'separate_debit_credit',
                    columns: [
                        'booking_date' => 'Buchungsdatum|Booking date|Date de comptabilisation|Data di contabilizzazione|'.self::DATE,
                        'value_date' => 'Valuta|Value date|Date de valeur|Data valuta',
                        'description' => 'Beschreibung|Merchant|Description|Descrizione|Libellé',
                        'debit_amount' => 'Belastung|Debit|Addebito|Débit',
                        'credit_amount' => 'Gutschrift|Credit|Accredito|Crédit',
                        'currency' => 'Währung|Currency|Divisa|Devise',
                        'reference' => 'Referenz|Reference|Riferimento|Référence',
                    ],
                ),
            ],
            [
                'code' => 'TWINT_ACQUIRING', 'name' => 'TWINT Acquiring', 'provider_type' => ProviderType::PSP, 'file_format' => FileFormat::CSV, 'rules' => ['invoice_reference', 'customer_code'],
                'parser_config' => self::config(
                    delimiter: ';', date: 'auto', decimal: '.', thousands: "'",
                    columns: [
                        'booking_date' => 'Datum|Date|Data|Transaktionsdatum|Transaction date',
                        'value_date' => 'Auszahlungsdatum|Payout date|Data di pagamento|Date de paiement',
                        'description' => 'Verkaufsstelle|Store|Punto vendita|Point de vente|Beschreibung|Description',
                        'reference' => 'Transaktions-ID|Transaction ID|ID transazione|ID de transaction',
                        'amount' => 'Nettobetrag|Net amount|Importo netto|Montant net',
                        'fee_amount' => 'Gebühr|Fee|Commissione|Commission',
                        'currency' => 'Währung|Currency|Divisa|Devise',
                    ],
                ),
            ],
            [
                'code' => 'NEXI', 'name' => 'Nexi', 'provider_type' => ProviderType::CREDIT_CARD, 'file_format' => FileFormat::CSV, 'rules' => $rules,
                'parser_config' => self::config(
                    delimiter: ';', date: 'dd/MM/yyyy', decimal: ',', thousands: '.', invert: true,
                    columns: [
                        'booking_date' => 'Data contabile|Data registrazione|Booking date|'.self::DATE,
                        'value_date' => 'Data valuta|Value date',
                        'description' => 'Descrizione|Esercente|Description|Merchant',
                        'amount' => 'Importo|Importo EUR|Amount',
                        'currency' => 'Divisa|Valuta|Currency',
                        'reference' => 'Riferimento|Codice operazione|Reference',
                        'original_amount' => 'Importo originale|Importo in divisa|Original amount',
                        'original_currency' => 'Divisa originale|Original currency',
                    ],
                ),
            ],
            [
                'code' => 'AMERICAN_EXPRESS', 'name' => 'American Express', 'provider_type' => ProviderType::CREDIT_CARD, 'file_format' => FileFormat::CSV, 'rules' => $rules,
                'parser_config' => self::config(
                    delimiter: ',', date: 'dd/MM/yyyy', decimal: '.', thousands: ',', invert: true,
                    columns: [
                        'booking_date' => 'Date|Datum|Data|Date de transaction',
                        'description' => 'Description|Beschreibung|Descrizione|Libellé',
                        'amount' => 'Amount|Betrag|Importo|Montant',
                        'reference' => 'Reference|Referenz|Riferimento|Référence',
                        'counterparty_name' => 'Appears On Your Statement As|Erscheint auf Ihrer Abrechnung als|Compare sull\'estratto conto come',
                    ],
                ),
            ],
            [
                'code' => 'PAYPAL', 'name' => 'PayPal', 'provider_type' => ProviderType::PSP, 'file_format' => FileFormat::CSV, 'rules' => ['invoice_reference', 'customer_code'],
                'parser_config' => self::config(
                    delimiter: ',', date: 'auto', decimal: '.', thousands: ',',
                    columns: [
                        'booking_date' => 'Date|Datum|Data',
                        'description' => 'Description|Beschreibung|Descrizione|Type|Typ|Tipo',
                        'counterparty_name' => 'Name|Nome|Nom',
                        'reference' => 'Transaction ID|Transaktionscode|Codice transazione|Numéro de transaction',
                        'amount' => 'Net|Netto|Montant net',
                        'fee_amount' => 'Fee|Gebühr|Tariffa|Frais',
                        'currency' => 'Currency|Währung|Valuta|Devise',
                    ],
                ),
            ],
            [
                'code' => 'STRIPE', 'name' => 'Stripe', 'provider_type' => ProviderType::PSP, 'file_format' => FileFormat::CSV, 'rules' => ['invoice_reference', 'customer_code'],
                'parser_config' => self::config(
                    delimiter: ',', date: 'auto', decimal: '.', thousands: null,
                    columns: [
                        'booking_date' => 'created|Created (UTC)|Created',
                        'value_date' => 'available_on|Available On (UTC)|Available On',
                        'description' => 'description|Description',
                        'reference' => 'id|ID',
                        'amount' => 'net|Net',
                        'fee_amount' => 'fee|Fee',
                        'currency' => 'currency|Currency',
                        'counterparty_name' => 'customer_email|Customer Email|Customer Name',
                    ],
                ),
            ],
            [
                'code' => 'WISE_BUSINESS', 'name' => 'Wise Business', 'provider_type' => ProviderType::FINTECH, 'file_format' => FileFormat::CSV, 'rules' => ['bank_fees', 'invoice_reference', 'customer_code'],
                'parser_config' => self::config(
                    delimiter: ',', date: 'dd-MM-yyyy', decimal: '.', thousands: null,
                    columns: [
                        'booking_date' => 'Date',
                        'value_date' => 'Date',
                        'description' => 'Description',
                        'reference' => 'TransferWise ID|Wise ID',
                        'amount' => 'Amount',
                        'fee_amount' => 'Total fees',
                        'currency' => 'Currency',
                        'exchange_rate' => 'Exchange Rate',
                        'counterparty_name' => 'Payee Name|Payer Name|Merchant',
                    ],
                ),
            ],
            [
                'code' => 'WISE_BUSINESS_MT940', 'name' => 'Wise Business (MT940)', 'provider_type' => ProviderType::FINTECH, 'file_format' => FileFormat::MT940, 'rules' => ['bank_fees', 'invoice_reference', 'customer_code'],
                'parser_config' => self::config(delimiter: 'auto', date: 'auto', decimal: null, thousands: null, columns: []),
            ],
            [
                'code' => 'REVOLUT_BUSINESS', 'name' => 'Revolut Business', 'provider_type' => ProviderType::FINTECH, 'file_format' => FileFormat::CSV, 'rules' => ['bank_fees', 'invoice_reference', 'customer_code'],
                'parser_config' => self::config(
                    delimiter: ',', date: 'auto', decimal: '.', thousands: null, fee: 'gross_in_amount',
                    columns: [
                        'booking_date' => 'Completed Date|Date completed (UTC)|Date completed',
                        'value_date' => 'Started Date|Date started (UTC)|Date started',
                        'description' => 'Description',
                        'reference' => 'Reference|ID',
                        'amount' => 'Amount',
                        'fee_amount' => 'Fee',
                        'currency' => 'Currency',
                    ],
                ),
            ],
            [
                'code' => 'REVOLUT_BUSINESS_MT940', 'name' => 'Revolut Business (MT940)', 'provider_type' => ProviderType::FINTECH, 'file_format' => FileFormat::MT940, 'rules' => ['bank_fees', 'invoice_reference', 'customer_code'],
                'parser_config' => self::config(delimiter: 'auto', date: 'auto', decimal: null, thousands: null, columns: []),
            ],
        ];
    }

    /**
     * Default rules of the presets, by key. Rules that need a ledger account the engine does not know (FX differences) are shipped inactive: the company
     * activates them on its clone and picks the account.
     *
     * @return array<string, array{name: string, priority: int, is_active: bool, stop_on_match: bool, match_field: string, pattern: string, conditions: array<string, mixed>|null, action_type: string, extraction_group: string|null, booking_template: array<string, mixed>|null}>
     */
    public static function rules(): array
    {
        return [
            // Bank and card charges at the start of the narrative (an anchored pattern: "spese condominiali" paid to a supplier is not a bank fee).
            'bank_fees' => [
                'name' => 'BANK_IMPORT.RULE.BANK_FEES', 'priority' => 50, 'is_active' => true, 'stop_on_match' => true, 'match_field' => 'description',
                'pattern' => '^\s*(?:COMMISSION[EI]?|SPESE\s+TENUTA\s+CONTO|SPESE\s+BANCARIE|CANONE\s+(?:CONTO|CARTA|MENSILE|ANNUALE)|GEB(?:Ü|UE)HR(?:EN)?|KONTOF(?:Ü|UE)HRUNG|JAHRESGEB(?:Ü|UE)HR|FRAIS\s+(?:BANCAIRES|DE\s+TENUE)|TARIFFA\s+(?:CONTO|CARTA))',
                'conditions' => ['direction' => 'debit'], 'action_type' => 'direct_gl_posting', 'extraction_group' => null,
                'booking_template' => ['category' => 'bank_expense'],
            ],
            'invoice_reference' => [
                'name' => 'BANK_IMPORT.RULE.INVOICE_REFERENCE', 'priority' => 80, 'is_active' => true, 'stop_on_match' => false, 'match_field' => 'description',
                'pattern' => '(?:INV(?:OICE)?|FATT(?:URA)?|FT|RE(?:CHNUNG)?|FACTURE)[\s.:#°-]*(?:N(?:R|O|UM)?\.?[\s:]*)?((?=[A-Z0-9/_-]*\d)[A-Z0-9][A-Z0-9/_-]{2,24})',
                'conditions' => ['direction' => 'credit'], 'action_type' => 'extract_invoice_ref', 'extraction_group' => '1', 'booking_template' => null,
            ],
            'customer_code' => [
                'name' => 'BANK_IMPORT.RULE.CUSTOMER_CODE', 'priority' => 85, 'is_active' => true, 'stop_on_match' => false, 'match_field' => 'description',
                'pattern' => '(?:CLI(?:ENTE)?|CUST(?:OMER)?|KUNDE(?:N)?|CLIENT)[\s.:#°-]*(?:N(?:R|O|UM)?\.?[\s:]*)?((?=[A-Z0-9]*\d)[A-Z0-9]{3,12})',
                'conditions' => ['direction' => 'credit'], 'action_type' => 'extract_customer_code', 'extraction_group' => '1', 'booking_template' => null,
            ],
            'fx_difference' => [
                'name' => 'BANK_IMPORT.RULE.FX_DIFFERENCE', 'priority' => 60, 'is_active' => false, 'stop_on_match' => false,
                'match_field' => 'description',
                'pattern' => '\b(?:DIFFERENZA\s+CAMBIO|CAMBIO\s+(?:VALUTA|DIVISA)|KURSDIFFERENZ|WECHSELKURSDIFFERENZ|DIFF[ÉE]RENCE\s+DE\s+CHANGE|FX\s+(?:GAIN|LOSS|DIFFERENCE)|EXCHANGE\s+(?:GAIN|LOSS))\b',
                'conditions' => null, 'action_type' => 'fx_difference', 'extraction_group' => null, 'booking_template' => null,
            ],
        ];
    }

    /**
     * @param  array<string, string>  $columns
     * @return array<string, mixed>
     */
    private static function config(string $delimiter, string $date, ?string $decimal, ?string $thousands, array $columns, string $mode = 'single_signed', bool $invert = false, string $fee = 'net_in_amount'): array
    {
        return [
            'encoding' => 'auto', 'delimiter' => $delimiter, 'enclosure' => '"', 'escape' => '\\', 'header_row_index' => 0, 'skip_footer_rows' => 0,
            'date_format' => $date, 'decimal_separator' => $decimal, 'thousands_separator' => $thousands, 'amount_mode' => $mode,
            'column_mappings' => $columns, 'fee_mode' => $fee, 'invert_sign' => $invert,
        ];
    }
}
