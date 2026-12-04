<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services;

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\FieldDataType;

/**
 * The standard data bindings a template may use (`{{Document.Customer.VatNumber}}`). The rows are seeded as system binding fields; this class is the
 * single source of the paths the expression validator accepts besides the custom calculated fields of the tenant (`Calc.*`).
 */
final class BindingCatalog
{
    public const array CATEGORIES = ['header', 'customer', 'company', 'lines', 'vat', 'totals', 'transport', 'payment', 'legal', 'page', 'label', 'payslip', 'captions', 'calculated'];

    /**
     * Captions the engine prints in the language of the recipient (`{{Caption.Total}}`): the system templates use them instead of fixed texts. The lang key is the
     * snake case of the name (`PaymentTerms` is `print_designer.captions.payment_terms`).
     */
    public const array CAPTIONS = [
        'Invoice', 'Quote', 'DeliveryNote', 'DunningLetter', 'Payslip', 'Date', 'DueDate', 'Number', 'Customer', 'VatNumber', 'TaxCode', 'SdiCode', 'Pec', 'Net', 'Tax',
        'Total', 'AmountDue', 'PaymentTerms', 'PaymentMethod', 'Notes', 'Recipient', 'TransportReason', 'GoodsAppearance', 'PackagesCount', 'GrossWeight', 'NetWeight',
        'StartDateTime', 'Port', 'Carrier', 'Employee', 'Period', 'GrossPay', 'Deductions', 'NetPay', 'Quantity', 'Sku', 'ShipTo', 'Tracking', 'Iban', 'DunningText',
    ];

    private const array COMMERCIAL = [
        DocumentType::INVOICE->value, DocumentType::QUOTE->value, DocumentType::DELIVERY_NOTE_DDT->value, DocumentType::DUNNING_LETTER->value,
        DocumentType::FUNERAL_POSTER->value,
    ];

    private const array PRICED = [DocumentType::INVOICE->value, DocumentType::QUOTE->value, DocumentType::DUNNING_LETTER->value];

    /**
     * Standard fields: path, category, data type, the document types they apply to (`*` = all).
     *
     * @return list<array{path: string, category: string, data_type: FieldDataType, documents: list<string>|string}>
     */
    public static function definitions(): array
    {
        $string = FieldDataType::STRING;
        $currency = FieldDataType::CURRENCY;
        $number = FieldDataType::NUMBER;
        $date = FieldDataType::DATE;
        $all = '*';
        $rows = [];
        $add = static function (string $path, string $category, FieldDataType $type, array|string $documents) use (&$rows): void {
            $rows[] = ['path' => $path, 'category' => $category, 'data_type' => $type, 'documents' => $documents];
        };

        foreach ([
            ['Document.Number', $string], ['Document.Date', $date], ['Document.DueDate', $date], ['Document.Type', $string], ['Document.Currency', $string],
            ['Document.Language', $string], ['Document.Notes', FieldDataType::HTML_RICH_TEXT], ['Document.Reference', $string],
            ['Document.SplitPayment', FieldDataType::BOOLEAN], ['Document.StampDuty', FieldDataType::BOOLEAN], ['Document.ReverseCharge', FieldDataType::BOOLEAN],
        ] as [$path, $type]) {
            $add($path, 'header', $type, self::COMMERCIAL);
        }

        foreach (['Name', 'VatNumber', 'TaxCode', 'SdiCode', 'Pec', 'Address', 'Zip', 'City', 'Country', 'Email'] as $field) {
            $add('Document.Customer.'.$field, 'customer', $string, self::COMMERCIAL);
        }

        foreach (['Name', 'VatNumber', 'Address', 'Zip', 'City', 'Country', 'Phone', 'Email'] as $field) {
            $add('Company.'.$field, 'company', $string, $all);
        }

        $add('Brand.Name', 'company', $string, $all);
        $add('Brand.Logo', 'company', FieldDataType::IMAGE, $all);
        $add('Brand.SecondaryLogo', 'company', FieldDataType::IMAGE, $all);
        $add('Brand.IbanChf', 'company', $string, $all);
        $add('Brand.IbanEur', 'company', $string, $all);
        $add('Brand.QrIban', 'company', $string, $all);

        foreach ([
            ['Line.Position', $number], ['Line.Description', $string], ['Line.Quantity', $number], ['Line.Unit', $string], ['Line.UnitPrice', $currency],
            ['Line.TaxRate', $number], ['Line.Discount', $number], ['Line.Total', $currency], ['Line.Natura', $string],
        ] as [$path, $type]) {
            $add($path, 'lines', $type, $path === 'Line.Quantity' || $path === 'Line.Description' || $path === 'Line.Unit' || $path === 'Line.Position' ? self::COMMERCIAL : self::PRICED);
        }

        $add('Line.Batch', 'lines', $string, [DocumentType::DELIVERY_NOTE_DDT->value]);

        foreach ([['Vat.Description', $string], ['Vat.Rate', $number], ['Vat.Taxable', $currency], ['Vat.Tax', $currency], ['Vat.Natura', $string]] as [$path, $type]) {
            $add($path, 'vat', $type, self::PRICED);
        }

        foreach (['Net', 'Discount', 'Tax', 'GrandTotal', 'StampDutyAmount', 'WithholdingAmount', 'AmountDue'] as $field) {
            $add('Document.Totals.'.$field, 'totals', $currency, self::PRICED);
        }

        foreach ([
            ['Transport.Reason', $string], ['Transport.GoodsAppearance', $string], ['Transport.PackagesCount', $number], ['Transport.GrossWeight', $number],
            ['Transport.NetWeight', $number], ['Transport.StartDateTime', $date], ['Transport.Port', $string], ['Transport.Carrier', $string],
            ['Transport.LicensePlate', $string], ['Transport.DestinationAddress', $string],
        ] as [$path, $type]) {
            $add($path, 'transport', $type, [DocumentType::DELIVERY_NOTE_DDT->value]);
        }

        foreach ([
            ['Document.Payment.Method', $string], ['Document.Payment.Terms', $string], ['Document.Payment.Iban', $string], ['Document.Payment.Reference', $string],
            ['Payment.QrBill', FieldDataType::QR_CODE], ['Payment.Qr', FieldDataType::QR_CODE],
        ] as [$path, $type]) {
            $add($path, 'payment', $type, self::PRICED);
        }

        foreach (['Legal.CourtesyDisclaimer', 'Legal.SplitPaymentNotice', 'Legal.StampDutyNotice'] as $path) {
            $add($path, 'legal', $string, self::PRICED);
        }

        foreach ([['Page.Number', $number], ['Page.Total', $number], ['Page.BroughtForwardLabel', $string], ['Page.CarriedForwardLabel', $string]] as [$path, $type]) {
            $add($path, 'page', $type, $all);
        }

        foreach ([
            ['Label.Sku', $string], ['Label.Description', $string], ['Label.Barcode', FieldDataType::BARCODE], ['Label.Quantity', $number],
            ['Label.ShipToName', $string], ['Label.ShipToAddress', $string], ['Label.TrackingCode', $string],
        ] as [$path, $type]) {
            $add($path, 'label', $type, [DocumentType::ZPL_LABEL->value]);
        }

        foreach ([
            ['Payslip.EmployeeName', $string], ['Payslip.EmployeeCode', $string], ['Payslip.Period', $string], ['Payslip.Gross', $currency],
            ['Payslip.Deductions', $currency], ['Payslip.Net', $currency], ['Payslip.PaymentDate', $date],
        ] as [$path, $type]) {
            $add($path, 'payslip', $type, [DocumentType::PAYSLIP->value]);
        }

        foreach (self::CAPTIONS as $caption) {
            $add('Caption.'.$caption, 'captions', $string, $all);
        }

        return $rows;
    }

    /**
     * Every standard path.
     *
     * @return list<string>
     */
    public static function paths(): array
    {
        return array_map(static fn (array $row): string => $row['path'], self::definitions());
    }

    /** `PaymentTerms` becomes `payment_terms`. */
    public static function captionLangKey(string $caption): string
    {
        return strtolower((string) preg_replace('/(?<!^)[A-Z]/', '_$0', $caption));
    }

    /** `Document.Customer.VatNumber` becomes `PRINTD.FIELD.Document_Customer_VatNumber`. */
    public static function translationKey(string $path): string
    {
        return 'PRINTD.FIELD.'.str_replace('.', '_', $path);
    }

    /**
     * Whether a standard field applies to the document type.
     *
     * @param  list<string>|string  $documents
     */
    public static function appliesTo(array|string $documents, DocumentType $type): bool
    {
        return $documents === '*' || in_array($type->value, (array) $documents, true);
    }
}
