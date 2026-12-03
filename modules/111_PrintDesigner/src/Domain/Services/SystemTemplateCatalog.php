<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services;

use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Enums\Orientation;
use Modules\PrintDesigner\Domain\Enums\PageSize;
use Modules\PrintDesigner\Domain\Enums\ZoneType;

/**
 * The out-of-the-box templates every tenant sees: a Swiss QR-bill invoice, an Italian courtesy copy of the FatturaPA invoice, a quote, an Italian DDT, a dunning
 * letter, a payslip, a 100 x 150 mm shipping label and a funeral poster. All texts are `{{Caption.*}}` captions printed in the language of the recipient.
 * Every layout satisfies the compliance rules of its zones (the tests render and validate each one).
 */
final class SystemTemplateCatalog
{
    /**
     * @return list<array{key: string, document_type: DocumentType, page_size: PageSize, orientation: Orientation, custom_width_mm: float|null, custom_height_mm: float|null, zones: list<ZoneType>, default: bool, layout: array<string, mixed>}>
     */
    public static function all(): array
    {
        $a4 = [PageSize::A4, Orientation::PORTRAIT, null, null];

        return [
            self::entry('invoice_swiss_qr', DocumentType::INVOICE, $a4, [ZoneType::SWISS_QR_BILL], false, self::swissInvoice()),
            self::entry('invoice_it_courtesy', DocumentType::INVOICE, $a4, [ZoneType::ITALIAN_COURTESY_FOOTER], false, self::italianInvoice()),
            self::entry('quote_standard', DocumentType::QUOTE, $a4, [], true, self::quote()),
            self::entry('delivery_note_it', DocumentType::DELIVERY_NOTE_DDT, $a4, [], true, self::deliveryNote()),
            self::entry('dunning_letter', DocumentType::DUNNING_LETTER, $a4, [], true, self::dunningLetter()),
            self::entry('payslip_standard', DocumentType::PAYSLIP, $a4, [], true, self::payslip()),
            self::entry('zpl_shipping_label_100x150', DocumentType::ZPL_LABEL, [PageSize::CUSTOM_LABEL, Orientation::PORTRAIT, 100.0, 150.0], [], true, self::label()),
            self::entry('funeral_poster', DocumentType::FUNERAL_POSTER, $a4, [], true, self::poster()),
        ];
    }

    /**
     * @param  array{0: PageSize, 1: Orientation, 2: float|null, 3: float|null}  $sheet
     * @param  list<ZoneType>  $zones
     * @param  array<string, mixed>  $layout
     * @return array{key: string, document_type: DocumentType, page_size: PageSize, orientation: Orientation, custom_width_mm: float|null, custom_height_mm: float|null, zones: list<ZoneType>, default: bool, layout: array<string, mixed>}
     */
    private static function entry(string $key, DocumentType $type, array $sheet, array $zones, bool $default, array $layout): array
    {
        return [
            'key' => $key, 'document_type' => $type, 'page_size' => $sheet[0], 'orientation' => $sheet[1], 'custom_width_mm' => $sheet[2], 'custom_height_mm' => $sheet[3],
            'zones' => $zones, 'default' => $default, 'layout' => $layout,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public static function swissInvoice(): array
    {
        $tableBottom = 160.0;
        $elements = [
            ...self::letterhead(),
            ...self::recipientAndTitle('Invoice', 44.0, 72.0),
            self::table('lines', 15, 88, 180, $tableBottom - 88, self::lineColumns(false)),
            ...self::totals($tableBottom),
            self::notes($tableBottom + 4.0),
            [
                'id' => 'iban_eur_block', 'type' => 'container', 'x' => 15, 'y' => $tableBottom + 26, 'width' => 90, 'height' => 5, 'z_index' => 1, 'flow' => 'after_table',
                'visible_if' => "Document.Currency == 'EUR'",
                'children' => [self::text('iban_eur', 0, 0, 90, 5, '{{Caption.Iban}} EUR: {{Brand.IbanEur}}', 8)],
            ],
            [
                'id' => 'qr_bill', 'type' => 'swiss_qr_bill', 'x' => 0, 'y' => 192, 'width' => 210, 'height' => 105, 'z_index' => 5,
                'qr_bill' => [
                    'perforation_scissors_line' => true, 'font_family' => 'Liberation Sans', 'title_pt' => 11, 'receipt_heading_pt' => 6, 'receipt_value_pt' => 8,
                    'payment_heading_pt' => 8, 'payment_value_pt' => 10, 'receipt' => ['width' => 62, 'height' => 105], 'payment' => ['width' => 148, 'height' => 105],
                    'qr' => ['size' => 46, 'cross' => 7], 'reference_type' => 'QRR', 'fields' => ['account', 'reference', 'additional_information', 'payable_by', 'currency', 'amount'],
                ],
            ],
        ];

        return ['schema_version' => 1, 'elements' => $elements];
    }

    /**
     * @return array<string, mixed>
     */
    public static function italianInvoice(): array
    {
        $tableBottom = 212.0;
        $elements = [
            ...self::letterhead(),
            ...self::recipientAndTitle('Invoice', 44.0, 77.0),
            self::text('customer_sdi', 15, 66, 100, 9, "{{Caption.SdiCode}}: {{Document.Customer.SdiCode}}\n{{Caption.Pec}}: {{Document.Customer.Pec}}", 8.5),
            self::table('lines', 15, 92, 180, $tableBottom - 92, self::lineColumns(true)),
            [
                'id' => 'vat', 'type' => 'table', 'x' => 15, 'y' => $tableBottom + 4, 'width' => 120, 'height' => 18, 'z_index' => 1, 'flow' => 'after_table',
                'style' => ['font_size_pt' => 8.5],
                'table' => [
                    'source' => 'VatRows', 'repeat_header' => false, 'carry_forward' => false, 'row_height' => 5, 'header_height' => 6,
                    'columns' => [
                        self::column('Vat.Description', 'PRINTD.COL.vat_description', 30), self::column('Vat.Rate', 'PRINTD.COL.vat_rate', 20, 'right'),
                        self::column('Vat.Taxable', 'PRINTD.COL.vat_taxable', 35, 'right'), self::column('Vat.Tax', 'PRINTD.COL.vat_tax', 35, 'right'),
                    ],
                ],
            ],
            ...self::totals($tableBottom, 135.0, 25.0, 35.0),
            self::text('split_notice', 15, $tableBottom + 26, 180, 8, '{{Legal.SplitPaymentNotice}}', 8, ['visible_if' => 'Document.SplitPayment', 'flow' => 'after_table']),
            self::text('stamp_notice', 15, $tableBottom + 34, 180, 8, '{{Legal.StampDutyNotice}}', 8, ['visible_if' => 'Document.StampDuty', 'flow' => 'after_table']),
            self::notes($tableBottom + 42.0),
            [
                'id' => 'courtesy_footer', 'type' => 'legal_footer', 'x' => 15, 'y' => 279, 'width' => 180, 'height' => 15, 'z_index' => 2, 'region' => 'footer', 'repeat' => 'all',
                'content' => '{{Legal.CourtesyDisclaimer}}', 'style' => ['font_size_pt' => 7.5, 'text_align' => 'center'],
            ],
        ];

        return ['schema_version' => 1, 'elements' => $elements];
    }

    /**
     * @return array<string, mixed>
     */
    public static function quote(): array
    {
        $tableBottom = 238.0;

        return ['schema_version' => 1, 'elements' => [
            ...self::letterhead(),
            ...self::recipientAndTitle('Quote', 44.0, 72.0),
            self::table('lines', 15, 88, 180, $tableBottom - 88, self::lineColumns(false)),
            ...self::totals($tableBottom),
            self::notes($tableBottom + 4.0),
        ]];
    }

    /**
     * @return array<string, mixed>
     */
    public static function deliveryNote(): array
    {
        $tableBottom = 170.0;

        return ['schema_version' => 1, 'elements' => [
            ...self::letterhead(),
            self::text('recipient', 15, 44, 90, 24, "{{Caption.Recipient}}\n{{Document.Customer.Name}}\n{{Transport.DestinationAddress}}", 10),
            self::text('title', 15, 72, 100, 9, '{{Caption.DeliveryNote}} {{Document.Number}}', 14, ['style' => ['font_size_pt' => 14, 'font_weight' => 'bold']]),
            self::text('meta', 120, 44, 75, 12, '{{Caption.Date}}: {{Document.Date}}', 9.5),
            self::table('lines', 15, 88, 180, $tableBottom - 88, [
                self::column('Line.Position', 'PRINTD.COL.position', 10), self::column('Line.Description', 'PRINTD.COL.description', 100),
                self::column('Line.Quantity', 'PRINTD.COL.quantity', 25, 'right'), self::column('Line.Unit', 'PRINTD.COL.unit', 20), self::column('Line.Batch', 'PRINTD.COL.batch', 25),
            ], false),
            self::text(
                'transport_block', 15, $tableBottom + 4, 180, 38,
                "{{Caption.TransportReason}}: {{Transport.Reason}}\n{{Caption.GoodsAppearance}}: {{Transport.GoodsAppearance}}\n{{Caption.PackagesCount}}: {{Transport.PackagesCount}}\n"
                ."{{Caption.GrossWeight}}: {{Transport.GrossWeight}} kg\n{{Caption.NetWeight}}: {{Transport.NetWeight}} kg\n{{Caption.Port}}: {{Transport.Port}}\n{{Caption.Carrier}}: {{Transport.Carrier}}",
                9.5, ['flow' => 'after_table'],
            ),
            [
                'id' => 'transport_start', 'type' => 'field', 'x' => 15, 'y' => $tableBottom + 44, 'width' => 120, 'height' => 6, 'z_index' => 1, 'flow' => 'after_table',
                'binding' => '{{Transport.StartDateTime}}', 'format' => ['type' => 'datetime'], 'style' => ['font_size_pt' => 9.5],
            ],
            self::text('transport_start_caption', 15, $tableBottom + 51, 120, 6, '{{Caption.StartDateTime}}', 7.5, ['flow' => 'after_table']),
            ...self::signatures($tableBottom + 60.0),
        ]];
    }

    /**
     * @return array<string, mixed>
     */
    public static function dunningLetter(): array
    {
        return ['schema_version' => 1, 'elements' => [
            ...self::letterhead(),
            self::text('recipient', 15, 44, 90, 22, "{{Document.Customer.Name}}\n{{Document.Customer.Address}}\n{{Document.Customer.Zip}} {{Document.Customer.City}}", 10),
            self::text('title', 15, 76, 120, 9, '{{Caption.DunningLetter}}', 14, ['style' => ['font_size_pt' => 14, 'font_weight' => 'bold']]),
            [
                'id' => 'body', 'type' => 'rich_text', 'x' => 15, 'y' => 92, 'width' => 180, 'height' => 40, 'z_index' => 1,
                'content' => '<p>{{Caption.DunningText}}</p>', 'style' => ['font_size_pt' => 10.5, 'line_height' => 1.4],
            ],
            self::text(
                'amounts', 15, 138, 120, 22,
                "{{Caption.Number}}: {{Document.Number}}\n{{Caption.Date}}: {{Document.Date}}\n{{Caption.DueDate}}: {{Document.DueDate}}\n{{Caption.AmountDue}}: {{Document.Totals.AmountDue}}",
                10.5,
            ),
        ]];
    }

    /**
     * @return array<string, mixed>
     */
    public static function payslip(): array
    {
        return ['schema_version' => 1, 'elements' => [
            ...self::letterhead(),
            self::text('title', 15, 44, 120, 9, '{{Caption.Payslip}}', 14, ['style' => ['font_size_pt' => 14, 'font_weight' => 'bold']]),
            self::text('employee', 15, 58, 120, 14, "{{Caption.Employee}}: {{Payslip.EmployeeName}} ({{Payslip.EmployeeCode}})\n{{Caption.Period}}: {{Payslip.Period}}", 10.5),
            self::text('amount_labels', 15, 90, 110, 12, "{{Caption.GrossPay}}\n{{Caption.Deductions}}", 10.5),
            self::text('amount_values', 125, 90, 70, 12, "{{Payslip.Gross}}\n{{Payslip.Deductions}}", 10.5, ['style' => ['font_size_pt' => 10.5, 'text_align' => 'right']]),
            ['id' => 'rule', 'type' => 'divider', 'x' => 15, 'y' => 106, 'width' => 180, 'height' => 0.3, 'z_index' => 1, 'divider' => ['orientation' => 'horizontal']],
            self::text('net_label', 15, 110, 110, 8, '{{Caption.NetPay}}', 12, ['style' => ['font_size_pt' => 12, 'font_weight' => 'bold']]),
            [
                'id' => 'net_value', 'type' => 'field', 'x' => 125, 'y' => 110, 'width' => 70, 'height' => 8, 'z_index' => 1, 'binding' => '{{Payslip.Net}}',
                'style' => ['font_size_pt' => 12, 'font_weight' => 'bold', 'text_align' => 'right'],
            ],
            [
                'id' => 'payment_date', 'type' => 'field', 'x' => 125, 'y' => 122, 'width' => 70, 'height' => 6, 'z_index' => 1, 'binding' => '{{Payslip.PaymentDate}}',
                'style' => ['font_size_pt' => 9, 'text_align' => 'right'],
            ],
        ]];
    }

    /**
     * @return array<string, mixed>
     */
    public static function label(): array
    {
        return ['schema_version' => 1, 'zpl' => ['dpi' => 203], 'elements' => [
            self::text('description', 5, 5, 90, 14, '{{Label.Description}}', 16, ['style' => ['font_size_pt' => 16, 'font_weight' => 'bold']]),
            self::text('sku', 5, 20, 90, 8, '{{Caption.Sku}}: {{Label.Sku}}', 11),
            self::text('quantity', 5, 29, 90, 10, '{{Caption.Quantity}}: {{Label.Quantity}}', 14, ['style' => ['font_size_pt' => 14, 'font_weight' => 'bold']]),
            ['id' => 'rule', 'type' => 'divider', 'x' => 5, 'y' => 42, 'width' => 90, 'height' => 0.3, 'z_index' => 1, 'divider' => ['orientation' => 'horizontal']],
            self::text('ship_to', 5, 45, 90, 30, "{{Caption.ShipTo}}:\n{{Label.ShipToName}}\n{{Label.ShipToAddress}}", 11),
            ['id' => 'barcode', 'type' => 'barcode', 'x' => 5, 'y' => 80, 'width' => 90, 'height' => 25, 'z_index' => 1, 'barcode' => ['symbology' => 'code128', 'value' => '{{Label.Barcode}}']],
            ['id' => 'tracking_qr', 'type' => 'qr_code', 'x' => 5, 'y' => 110, 'width' => 32, 'height' => 32, 'z_index' => 1, 'barcode' => ['symbology' => 'qr', 'value' => '{{Label.TrackingCode}}']],
            self::text('tracking', 42, 120, 53, 12, "{{Caption.Tracking}}\n{{Label.TrackingCode}}", 10),
        ]];
    }

    /**
     * @return array<string, mixed>
     */
    public static function poster(): array
    {
        return ['schema_version' => 1, 'elements' => [
            self::text('name', 15, 60, 180, 30, '{{Document.Customer.Name}}', 36, ['style' => ['font_size_pt' => 36, 'font_weight' => 'bold', 'text_align' => 'center']]),
            [
                'id' => 'message', 'type' => 'rich_text', 'x' => 25, 'y' => 100, 'width' => 160, 'height' => 110, 'z_index' => 1,
                'content' => '{{Document.Notes}}', 'style' => ['font_size_pt' => 16, 'text_align' => 'center', 'line_height' => 1.5],
            ],
            [
                'id' => 'date', 'type' => 'field', 'x' => 15, 'y' => 225, 'width' => 180, 'height' => 10, 'z_index' => 1, 'binding' => '{{Document.Date}}',
                'style' => ['font_size_pt' => 14, 'text_align' => 'center'],
            ],
            self::text('company', 15, 270, 180, 8, '{{Company.Name}}', 11, ['style' => ['font_size_pt' => 11, 'text_align' => 'center']]),
        ]];
    }

    /**
     * Logo and company block on every page, the page numbering under them.
     *
     * @return list<array<string, mixed>>
     */
    private static function letterhead(): array
    {
        return [
            ['id' => 'logo', 'type' => 'image', 'x' => 15, 'y' => 10, 'width' => 50, 'height' => 18, 'z_index' => 1, 'region' => 'header', 'image' => ['source' => 'letterhead_logo', 'fit' => 'contain']],
            self::text('company', 115, 10, 80, 24, "{{Company.Name}}\n{{Company.Address}}\n{{Company.Zip}} {{Company.City}}\n{{Company.VatNumber}}", 8.5, [
                'region' => 'header', 'style' => ['font_size_pt' => 8.5, 'text_align' => 'right'],
            ]),
            ['id' => 'page_no', 'type' => 'page_number', 'x' => 150, 'y' => 36, 'width' => 45, 'height' => 5, 'z_index' => 1, 'region' => 'header', 'style' => ['font_size_pt' => 8, 'text_align' => 'right']],
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private static function recipientAndTitle(string $caption, float $top, float $titleTop): array
    {
        return [
            self::text('customer', 15, $top, 90, 22, "{{Document.Customer.Name}}\n{{Document.Customer.Address}}\n{{Document.Customer.Zip}} {{Document.Customer.City}}\n{{Caption.VatNumber}}: {{Document.Customer.VatNumber}}", 10),
            self::text('title', 15, $titleTop, 100, 9, '{{Caption.'.$caption.'}} {{Document.Number}}', 14, ['style' => ['font_size_pt' => 14, 'font_weight' => 'bold']]),
            self::text('meta', 120, $top, 75, 22, "{{Caption.Date}}: {{Document.Date}}\n{{Caption.DueDate}}: {{Document.DueDate}}\n{{Caption.PaymentTerms}}: {{Document.Payment.Terms}}", 9.5),
        ];
    }

    /**
     * Net, VAT and grand total under the table.
     *
     * @return list<array<string, mixed>>
     */
    private static function totals(float $tableBottom, float $x = 110.0, float $labelWidth = 50.0, float $valueWidth = 35.0): array
    {
        $right = ['font_size_pt' => 9.5, 'text_align' => 'right'];

        return [
            self::text('totals_labels', $x, $tableBottom + 4, $labelWidth, 18, "{{Caption.Net}}\n{{Caption.Tax}}\n{{Caption.Total}}", 9.5, ['flow' => 'after_table', 'style' => $right]),
            self::text('totals_values', $x + $labelWidth, $tableBottom + 4, $valueWidth, 18, "{{Document.Totals.Net}}\n{{Document.Totals.Tax}}\n{{Document.Totals.GrandTotal}}", 9.5, ['flow' => 'after_table', 'style' => ['font_weight' => 'bold'] + $right]),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private static function notes(float $y): array
    {
        return [
            'id' => 'notes', 'type' => 'rich_text', 'x' => 15, 'y' => $y, 'width' => 90, 'height' => 18, 'z_index' => 1, 'flow' => 'after_table',
            'content' => '{{Document.Notes}}', 'style' => ['font_size_pt' => 8],
        ];
    }

    /**
     * The carrier, driver and recipient signature boxes of the delivery note.
     *
     * @return list<array<string, mixed>>
     */
    private static function signatures(float $y): array
    {
        $boxes = [];

        foreach (['carrier' => 15.0, 'driver' => 77.5, 'recipient' => 140.0] as $role => $x) {
            $boxes[] = ['id' => 'signature_'.$role, 'type' => 'signature_box', 'x' => $x, 'y' => $y, 'width' => 55, 'height' => 18, 'z_index' => 1, 'flow' => 'after_table', 'role' => $role];
        }

        return $boxes;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private static function lineColumns(bool $withNatura): array
    {
        $columns = [
            self::column('Line.Position', 'PRINTD.COL.position', 8), self::column('Line.Description', 'PRINTD.COL.description', $withNatura ? 70 : 82),
            self::column('Line.Quantity', 'PRINTD.COL.quantity', 18, 'right'), self::column('Line.Unit', 'PRINTD.COL.unit', 12),
            self::column('Line.UnitPrice', 'PRINTD.COL.unit_price', 24, 'right'), self::column('Line.TaxRate', 'PRINTD.COL.tax_rate', 14, 'right'),
            self::column('Line.Total', 'PRINTD.COL.total', 22, 'right'),
        ];

        if ($withNatura) {
            $columns[] = self::column('Line.Natura', 'PRINTD.COL.natura', 12);
        }

        return $columns;
    }

    /**
     * @return array<string, mixed>
     */
    private static function column(string $key, string $labelKey, float $width, string $align = 'left'): array
    {
        return ['key' => $key, 'label_key' => $labelKey, 'width' => $width, 'align' => $align];
    }

    /**
     * @param  list<array<string, mixed>>  $columns
     * @return array<string, mixed>
     */
    private static function table(string $id, float $x, float $y, float $width, float $height, array $columns, bool $carry = true): array
    {
        return [
            'id' => $id, 'type' => 'table', 'x' => $x, 'y' => $y, 'width' => $width, 'height' => $height, 'z_index' => 1, 'style' => ['font_size_pt' => 9],
            'table' => ['source' => 'Lines', 'columns' => $columns, 'repeat_header' => true, 'carry_forward' => $carry, 'row_height' => 6, 'header_height' => 7, 'carry_forward_height' => 6],
        ];
    }

    /**
     * @param  array<string, mixed>  $extra
     * @return array<string, mixed>
     */
    private static function text(string $id, float $x, float $y, float $width, float $height, string $content, float $pt = 10, array $extra = []): array
    {
        $style = array_merge(['font_family' => 'Arial', 'font_size_pt' => $pt], is_array($extra['style'] ?? null) ? $extra['style'] : []);
        unset($extra['style']);

        return array_merge(['id' => $id, 'type' => 'text', 'x' => $x, 'y' => $y, 'width' => $width, 'height' => $height, 'z_index' => 1, 'content' => $content, 'style' => $style], $extra);
    }
}
