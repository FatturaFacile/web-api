<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\CustomFields\Models\PrintTemplate;

/**
 * Global system print templates of Mod 010 (Issue #254): a clean standard invoice, a modern branded invoice with the Swiss QR-bill, a standard quote and a
 * standard delivery note, so every company has working templates from the first run. Name and description are translation keys
 * (CUSTOM_FIELDS.TPL.<code>.name / .description, seeded in all four languages) and the blocks hold label keys only. The rows have no company (read only,
 * visible to all) and are matched by document type and code, so the seeder is idempotent.
 */
final class CustomFieldsPrintTemplateSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach (self::templates() as $template) {
            PrintTemplate::query()->updateOrCreate(
                ['document_type' => $template['document_type'], 'code' => $template['code'], 'is_system' => true],
                [
                    'name' => 'CUSTOM_FIELDS.TPL.'.$template['code'].'.name',
                    'description' => 'CUSTOM_FIELDS.TPL.'.$template['code'].'.description',
                    'language' => null,
                    'brand' => null,
                    'product_line' => null,
                    'page_format' => 'A4',
                    'orientation' => 'portrait',
                    'margins' => ['top' => 15, 'right' => 15, 'bottom' => 18, 'left' => 15],
                    'fonts' => $template['fonts'] ?? ['body' => 'Helvetica', 'heading' => 'Helvetica', 'size' => 9.5, 'source' => 'system'],
                    'palette' => $template['palette'] ?? ['primary' => '#1d4ed8', 'secondary' => '#cbd5e1', 'accent' => '#0f172a'],
                    'blocks' => $template['blocks'],
                    'custom_css' => null,
                    'is_default' => $template['is_default'],
                    'is_active' => true,
                    'version' => 1,
                ],
            );
        }
    }

    /**
     * @return list<array<string, mixed>>
     */
    public static function templates(): array
    {
        $header = ['id' => 'header', 'type' => 'company_header', 'props' => ['show_logo' => true, 'logo_height' => 18]];
        $customer = ['id' => 'customer', 'type' => 'customer_details', 'props' => ['title_key' => 'bill_to', 'custom_fields' => []]];
        $lines = ['id' => 'lines', 'type' => 'line_items', 'props' => ['zebra' => true, 'show_subtotal' => true]];

        return [
            [
                'document_type' => 'invoice',
                'code' => 'standard-clean-invoice',
                'is_default' => true,
                'blocks' => [
                    $header,
                    ['id' => 'rule-1', 'type' => 'divider', 'props' => ['thickness' => 2]],
                    $customer,
                    ['id' => 'meta', 'type' => 'document_meta', 'props' => ['fields' => ['number', 'date', 'due_date', 'reference']]],
                    ['id' => 'space-1', 'type' => 'spacer', 'props' => ['height' => 4]],
                    $lines,
                    ['id' => 'totals', 'type' => 'totals', 'props' => ['rows' => ['net', 'tax', 'gross', 'due']]],
                    ['id' => 'vat', 'type' => 'vat_summary', 'props' => []],
                    ['id' => 'pension', 'type' => 'pension_withholding', 'props' => []],
                    ['id' => 'bank', 'type' => 'bank_details', 'props' => ['show_method' => true, 'show_terms' => true]],
                    ['id' => 'footer', 'type' => 'footer', 'props' => ['text_key' => 'footer_thanks', 'page_numbers' => true]],
                ],
            ],
            [
                'document_type' => 'invoice',
                'code' => 'modern-branded-qr-invoice',
                'is_default' => false,
                'fonts' => ['body' => 'Inter', 'heading' => 'Montserrat', 'size' => 9.5, 'source' => 'google'],
                'palette' => ['primary' => '#0f766e', 'secondary' => '#99f6e4', 'accent' => '#134e4a'],
                'blocks' => [
                    $header,
                    ['id' => 'customer', 'type' => 'customer_details', 'props' => ['title_key' => 'bill_to', 'custom_fields' => []], 'style' => ['background' => '#f0fdfa', 'padding' => 3]],
                    ['id' => 'meta', 'type' => 'document_meta', 'props' => ['fields' => ['number', 'date', 'due_date', 'reference']]],
                    $lines,
                    ['id' => 'totals', 'type' => 'totals', 'props' => ['rows' => ['net', 'tax', 'gross', 'due']]],
                    ['id' => 'vat', 'type' => 'vat_summary', 'props' => []],
                    ['id' => 'pension', 'type' => 'pension_withholding', 'props' => []],
                    ['id' => 'bank', 'type' => 'bank_details', 'props' => ['show_method' => true, 'show_terms' => true]],
                    ['id' => 'footer', 'type' => 'footer', 'props' => ['text_key' => 'footer_thanks', 'page_numbers' => true]],
                    ['id' => 'qr', 'type' => 'swiss_qr_bill', 'props' => ['show_scissors' => true, 'page_break_before' => true]],
                ],
            ],
            [
                'document_type' => 'quote',
                'code' => 'standard-quote',
                'is_default' => true,
                'blocks' => [
                    $header,
                    ['id' => 'rule-1', 'type' => 'divider', 'props' => ['thickness' => 2]],
                    ['id' => 'customer', 'type' => 'customer_details', 'props' => ['title_key' => 'bill_to', 'custom_fields' => []]],
                    ['id' => 'meta', 'type' => 'document_meta', 'props' => ['fields' => ['number', 'date', 'valid_until', 'reference']]],
                    ['id' => 'space-1', 'type' => 'spacer', 'props' => ['height' => 4]],
                    $lines,
                    ['id' => 'totals', 'type' => 'totals', 'props' => ['rows' => ['net', 'tax', 'gross']]],
                    ['id' => 'vat', 'type' => 'vat_summary', 'props' => []],
                    ['id' => 'footer', 'type' => 'footer', 'props' => ['text_key' => 'footer_quote_validity', 'page_numbers' => true]],
                ],
            ],
            [
                'document_type' => 'delivery_note',
                'code' => 'standard-delivery-note',
                'is_default' => true,
                'blocks' => [
                    $header,
                    ['id' => 'rule-1', 'type' => 'divider', 'props' => ['thickness' => 2]],
                    ['id' => 'customer', 'type' => 'customer_details', 'props' => ['title_key' => 'ship_to', 'custom_fields' => []]],
                    ['id' => 'meta', 'type' => 'document_meta', 'props' => ['fields' => ['number', 'date', 'reference']]],
                    ['id' => 'space-1', 'type' => 'spacer', 'props' => ['height' => 4]],
                    ['id' => 'lines', 'type' => 'line_items', 'props' => ['columns' => ['description', 'quantity'], 'zebra' => true, 'show_subtotal' => false]],
                    ['id' => 'footer', 'type' => 'footer', 'props' => ['text_key' => 'footer_delivery_note', 'page_numbers' => true]],
                ],
            ],
        ];
    }
}
