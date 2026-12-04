<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

/**
 * The building blocks of a print template (the palette of the designer) with their default properties. The label of each block is the translation key
 * CUSTOM_FIELDS.BLOCK.<type>, so the designer reads it from the seeded dictionary.
 */
final class BlockRegistry
{
    /** @var array<string, array<string, mixed>> */
    private const array BLOCKS = [
        'company_header' => ['props' => ['show_logo' => true, 'logo_height' => 18, 'show_vat' => true, 'show_contacts' => true], 'documents' => ['invoice', 'quote', 'delivery_note']],
        'customer_details' => ['props' => ['title_key' => 'bill_to', 'show_vat' => true, 'show_fiscal_code' => true, 'custom_fields' => []], 'documents' => ['invoice', 'quote', 'delivery_note']],
        'document_meta' => ['props' => ['fields' => ['number', 'date', 'due_date', 'reference']], 'documents' => ['invoice', 'quote', 'delivery_note']],
        'line_items' => ['props' => ['columns' => ['description', 'quantity', 'unit_price', 'discount_percentage', 'tax_rate', 'line_total'], 'show_subtotal' => true, 'zebra' => true], 'documents' => ['invoice', 'quote', 'delivery_note']],
        'totals' => ['props' => ['rows' => ['net', 'tax', 'gross', 'due']], 'documents' => ['invoice', 'quote']],
        'vat_summary' => ['props' => [], 'documents' => ['invoice', 'quote']],
        'pension_withholding' => ['props' => [], 'documents' => ['invoice']],
        'bank_details' => ['props' => ['show_method' => true, 'show_terms' => true], 'documents' => ['invoice', 'quote']],
        'swiss_qr_bill' => ['props' => ['show_scissors' => true, 'page_break_before' => true], 'documents' => ['invoice']],
        'rich_text' => ['props' => ['html' => ''], 'documents' => ['invoice', 'quote', 'delivery_note']],
        'custom_html' => ['props' => ['html' => ''], 'documents' => ['invoice', 'quote', 'delivery_note']],
        'divider' => ['props' => ['thickness' => 1], 'documents' => ['invoice', 'quote', 'delivery_note']],
        'spacer' => ['props' => ['height' => 8], 'documents' => ['invoice', 'quote', 'delivery_note']],
        'footer' => ['props' => ['text_key' => '', 'html' => '', 'page_numbers' => true], 'documents' => ['invoice', 'quote', 'delivery_note']],
    ];

    /**
     * @return list<string>
     */
    public static function types(): array
    {
        return array_keys(self::BLOCKS);
    }

    /**
     * @return array<string, array{props: array<string, mixed>, documents: list<string>}>
     */
    public static function catalog(): array
    {
        return self::BLOCKS;
    }

    /**
     * Positions of the blocks that do not apply to the document type (the Swiss QR bill, the VAT summary and the pension block are not for a delivery note).
     *
     * @param  array<int, mixed>  $blocks
     * @return list<int>
     */
    public static function unsupported(string $documentType, array $blocks): array
    {
        $positions = [];

        foreach (array_values($blocks) as $position => $block) {
            $type = is_array($block) ? (string) ($block['type'] ?? '') : '';

            if (isset(self::BLOCKS[$type]) && ! in_array($documentType, self::BLOCKS[$type]['documents'], true)) {
                $positions[] = $position;
            }
        }

        return $positions;
    }

    /**
     * @return array<string, mixed>
     */
    public static function defaults(string $type): array
    {
        return self::BLOCKS[$type]['props'] ?? [];
    }

    /**
     * Variables a template can read, by group (the designer's field picker adds the custom fields of the entities).
     *
     * @return array<string, list<string>>
     */
    public static function variables(): array
    {
        return [
            'document' => ['number', 'type', 'date', 'due_date', 'valid_until', 'currency', 'notes', 'custom_text'],
            'tenant' => ['name', 'vat_number', 'fiscal_code', 'iban', 'email', 'phone', 'website'],
            'customer' => ['name', 'vat_number', 'fiscal_code', 'email', 'phone'],
            'totals' => ['net', 'fund', 'tax', 'gross', 'rounding', 'stamp_duty', 'withholding_tax', 'enasarco', 'split_payment', 'due', 'paid', 'balance'],
            'payment' => ['method', 'terms', 'bank_name', 'iban'],
            'line' => ['description', 'quantity', 'unit_price', 'tax_rate', 'discount_percentage', 'line_total'],
            'qr' => ['iban', 'reference', 'currency', 'amount', 'message'],
        ];
    }
}
