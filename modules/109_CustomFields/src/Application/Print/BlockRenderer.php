<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

use Modules\CustomFields\Domain\Rules\ConditionEvaluator;

/**
 * Turns one block of a template into HTML. Every value is escaped; the free text blocks go through the template engine and the HTML sanitizer. Labels are
 * read from the `t` map of the data (the seeded CUSTOM_FIELDS.LBL.* texts in the language of the document), never written here.
 */
final class BlockRenderer
{
    public function __construct(
        private readonly TemplateEngine $engine,
        private readonly HtmlSanitizer $sanitizer,
        private readonly ConditionEvaluator $conditions,
    ) {}

    /**
     * @param  array<string, mixed>  $block  {id, type, props, style, visibility}
     * @param  array<string, mixed>  $data
     */
    public function render(array $block, array $data, string $driver): string
    {
        if (! $this->conditions->passes($block['visibility'] ?? null, $data)) {
            return '';
        }

        $props = array_replace(BlockRegistry::defaults((string) $block['type']), (array) ($block['props'] ?? []));
        $html = match ($block['type']) {
            'company_header' => $this->companyHeader($props, $data),
            'customer_details' => $this->customerDetails($props, $data),
            'document_meta' => $this->documentMeta($props, $data),
            'line_items' => $this->lineItems($props, $data),
            'totals' => $this->totals($props, $data),
            'vat_summary' => $this->vatSummary($data),
            'pension_withholding' => $this->pensionWithholding($data),
            'bank_details' => $this->bankDetails($props, $data),
            'swiss_qr_bill' => $this->swissQrBill($props, $data),
            'rich_text', 'custom_html' => $this->sanitizer->html($this->engine->render((string) ($props['html'] ?? ''), $data)),
            'divider' => '<hr style="border:0;border-top:'.(int) $props['thickness'].'px solid var(--secondary);margin:6px 0">',
            'spacer' => '<div style="height:'.(int) $props['height'].'mm"></div>',
            'footer' => $this->footer($props, $data, $driver),
            default => '',
        };

        if ($html === '') {
            return '';
        }

        $id = preg_replace('/[^A-Za-z0-9_-]/', '', (string) ($block['id'] ?? '')) ?? '';

        return '<section class="block block-'.e((string) $block['type']).'" data-block="'.e($id).'"'.$this->style((array) ($block['style'] ?? [])).'>'.$html.'</section>';
    }

    /**
     * @param  array<string, mixed>  $style  padding, margin, border, background, color, align, font_size, font_weight
     */
    private function style(array $style): string
    {
        $css = [];

        foreach (['padding' => 'padding', 'margin' => 'margin', 'font_size' => 'font-size', 'border_radius' => 'border-radius'] as $key => $property) {
            if (isset($style[$key]) && is_numeric($style[$key])) {
                $css[] = $property.':'.(float) $style[$key].($key === 'font_size' ? 'pt' : 'mm');
            }
        }

        if (isset($style['align']) && in_array($style['align'], ['left', 'center', 'right', 'justify'], true)) {
            $css[] = 'text-align:'.$style['align'];
        }

        if (isset($style['font_weight']) && in_array((string) $style['font_weight'], ['400', '500', '600', '700', 'normal', 'bold'], true)) {
            $css[] = 'font-weight:'.$style['font_weight'];
        }

        foreach (['background' => 'background-color', 'color' => 'color', 'border_color' => 'border-color'] as $key => $property) {
            if (isset($style[$key]) && is_string($style[$key]) && preg_match('/^#[0-9a-fA-F]{6}$/', $style[$key]) === 1) {
                $css[] = $property.':'.$style[$key];
            }
        }

        if (isset($style['border_width']) && is_numeric($style['border_width'])) {
            $css[] = 'border:'.(float) $style['border_width'].'px solid '.(is_string($style['border_color'] ?? null) && preg_match('/^#[0-9a-fA-F]{6}$/', $style['border_color']) === 1 ? $style['border_color'] : 'var(--secondary)');
        }

        return $css === [] ? '' : ' style="'.e(implode(';', $css)).'"';
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function label(array $data, string $key): string
    {
        return e((string) ($data['t'][$key] ?? $key));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function money(mixed $value, array $data): string
    {
        return e((string) $this->engine->applyFilter('money', $value, $data));
    }

    /**
     * @param  array<int, mixed>  $lines
     */
    private function lines(array $lines): string
    {
        return implode('<br>', array_map(static fn (mixed $line): string => e((string) $line), array_filter($lines, static fn (mixed $line): bool => $line !== '' && $line !== null)));
    }

    /**
     * @param  array<string, mixed>  $props
     * @param  array<string, mixed>  $data
     */
    private function companyHeader(array $props, array $data): string
    {
        $tenant = (array) ($data['tenant'] ?? []);
        $logo = (string) ($data['branding']['logo'] ?? '');
        $html = '<table class="header"><tr><td>';

        if (($props['show_logo'] ?? true) && str_starts_with($logo, 'data:image/')) {
            $html .= '<img src="'.e($logo).'" alt="" style="max-height:'.(int) $props['logo_height'].'mm;max-width:60mm">';
        } else {
            $html .= '<div class="company-name">'.e((string) ($tenant['name'] ?? '')).'</div>';
        }

        $html .= '</td><td class="right">';
        $html .= '<strong>'.e((string) ($tenant['name'] ?? '')).'</strong><br>'.$this->lines((array) ($tenant['address_lines'] ?? []));

        if ($props['show_vat'] ?? true) {
            $html .= '<br>'.e((string) ($tenant['vat_number'] ?? ''));
        }

        if ($props['show_contacts'] ?? true) {
            $html .= '<br>'.$this->lines([$tenant['email'] ?? '', $tenant['phone'] ?? '']);
        }

        return $html.'</td></tr></table>';
    }

    /**
     * @param  array<string, mixed>  $props
     * @param  array<string, mixed>  $data
     */
    private function customerDetails(array $props, array $data): string
    {
        $customer = (array) ($data['customer'] ?? []);
        $html = '<div class="box"><div class="box-title">'.$this->label($data, (string) ($props['title_key'] ?: 'bill_to')).'</div>';
        $html .= '<strong>'.e((string) ($customer['name'] ?? '')).'</strong><br>'.$this->lines((array) ($customer['address_lines'] ?? []));

        if (($props['show_vat'] ?? true) && ! empty($customer['vat_number'])) {
            $html .= '<br>'.$this->label($data, 'vat_number').': '.e((string) $customer['vat_number']);
        }

        if (($props['show_fiscal_code'] ?? true) && ! empty($customer['fiscal_code'])) {
            $html .= '<br>'.$this->label($data, 'fiscal_code').': '.e((string) $customer['fiscal_code']);
        }

        foreach ((array) ($props['custom_fields'] ?? []) as $key) {
            $key = (string) $key;
            $value = $customer['custom_fields_display'][$key] ?? $customer['custom_fields'][$key] ?? null;

            if ($value !== null && $value !== '') {
                $label = (string) ($customer['custom_field_labels'][$key] ?? $key);
                $html .= '<br>'.e($label).': '.e(is_array($value) ? implode(', ', $value) : (is_bool($value) ? ($value ? '✓' : '—') : (string) $value));
            }
        }

        return $html.'</div>';
    }

    /**
     * @param  array<string, mixed>  $props
     * @param  array<string, mixed>  $data
     */
    private function documentMeta(array $props, array $data): string
    {
        $document = (array) ($data['document'] ?? []);
        $rows = '';

        foreach ((array) $props['fields'] as $field) {
            $value = $document[(string) $field] ?? null;

            if ($value === null || $value === '') {
                continue;
            }

            $value = in_array($field, ['date', 'due_date', 'valid_until'], true) ? $this->engine->applyFilter('date', $value, $data) : $value;
            $rows .= '<tr><td class="muted">'.$this->label($data, 'meta_'.$field).'</td><td class="right"><strong>'.e((string) $value).'</strong></td></tr>';
        }

        return '<table class="meta">'.$rows.'</table>';
    }

    /**
     * @param  array<string, mixed>  $props
     * @param  array<string, mixed>  $data
     */
    private function lineItems(array $props, array $data): string
    {
        $columns = array_values(array_intersect((array) $props['columns'], ['description', 'quantity', 'unit_price', 'discount_percentage', 'tax_rate', 'line_total']));
        $html = '<table class="lines"><thead><tr>';

        foreach ($columns as $column) {
            $html .= '<th class="'.($column === 'description' ? 'left' : 'right').'">'.$this->label($data, 'col_'.$column).'</th>';
        }

        $html .= '</tr></thead><tbody>';
        $subtotal = 0.0;

        foreach ((array) ($data['lines'] ?? []) as $index => $line) {
            $html .= '<tr'.(($props['zebra'] ?? true) && $index % 2 === 1 ? ' class="zebra"' : '').'>';
            $subtotal += (float) ($line['line_total'] ?? 0);

            foreach ($columns as $column) {
                $value = $line[$column] ?? null;
                $cell = match ($column) {
                    'unit_price', 'line_total' => $this->money($value, $data),
                    'quantity' => e((string) $this->engine->applyFilter('number', $value, $data)),
                    'tax_rate', 'discount_percentage' => (float) $value > 0 ? e((string) $this->engine->applyFilter('number', $value, $data)).' %' : '',
                    default => nl2br(e((string) $value)),
                };
                $html .= '<td class="'.($column === 'description' ? 'left' : 'right').'">'.$cell.'</td>';
            }

            $html .= '</tr>';
        }

        if (($props['show_subtotal'] ?? true) && in_array('line_total', $columns, true)) {
            $html .= '<tr class="subtotal"><td colspan="'.max(1, count($columns) - 1).'" class="right">'.$this->label($data, 'subtotal').'</td><td class="right">'.$this->money($subtotal, $data).'</td></tr>';
        }

        return $html.'</tbody></table>';
    }

    /**
     * @param  array<string, mixed>  $props
     * @param  array<string, mixed>  $data
     */
    private function totals(array $props, array $data): string
    {
        $totals = (array) ($data['totals'] ?? []);
        $rows = '';

        foreach ((array) $props['rows'] as $row) {
            if (! array_key_exists((string) $row, $totals)) {
                continue;
            }

            $strong = in_array($row, ['gross', 'due'], true);
            $rows .= '<tr'.($strong ? ' class="strong"' : '').'><td>'.$this->label($data, 'total_'.$row).'</td><td class="right">'.$this->money($totals[$row], $data).'</td></tr>';
        }

        return '<table class="totals">'.$rows.'</table>';
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function vatSummary(array $data): string
    {
        $groups = [];

        foreach ((array) ($data['lines'] ?? []) as $line) {
            $rate = (string) (float) ($line['tax_rate'] ?? 0);
            $groups[$rate]['base'] = ($groups[$rate]['base'] ?? 0.0) + (float) ($line['line_total'] ?? 0);
        }

        ksort($groups, SORT_NUMERIC);
        $html = '<div class="box-title">'.$this->label($data, 'vat_summary').'</div><table class="lines"><thead><tr><th class="right">'.$this->label($data, 'vat_rate').'</th><th class="right">'.$this->label($data, 'vat_base').'</th><th class="right">'.$this->label($data, 'vat_amount').'</th></tr></thead><tbody>';

        foreach ($groups as $rate => $group) {
            $html .= '<tr><td class="right">'.e((string) $this->engine->applyFilter('number', (float) $rate, $data)).' %</td><td class="right">'.$this->money($group['base'], $data).'</td><td class="right">'.$this->money(round($group['base'] * (float) $rate / 100, 2), $data).'</td></tr>';
        }

        return $html.'</tbody></table>';
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function pensionWithholding(array $data): string
    {
        $totals = (array) ($data['totals'] ?? []);
        $rows = '';

        foreach (['fund', 'withholding_tax', 'enasarco', 'stamp_duty'] as $row) {
            if ((float) ($totals[$row] ?? 0) !== 0.0) {
                $rows .= '<tr><td>'.$this->label($data, $row).'</td><td class="right">'.$this->money($totals[$row], $data).'</td></tr>';
            }
        }

        return $rows === '' ? '' : '<table class="totals">'.$rows.'</table>';
    }

    /**
     * @param  array<string, mixed>  $props
     * @param  array<string, mixed>  $data
     */
    private function bankDetails(array $props, array $data): string
    {
        $payment = (array) ($data['payment'] ?? []);
        $rows = [];

        foreach ([['bank_name', 'bank_name'], ['iban', 'iban']] as [$key, $label]) {
            if (! empty($payment[$key])) {
                $rows[] = '<tr><td class="muted">'.$this->label($data, $label).'</td><td><strong>'.e((string) $payment[$key]).'</strong></td></tr>';
            }
        }

        if (($props['show_method'] ?? true) && ! empty($payment['method'])) {
            $rows[] = '<tr><td class="muted">'.$this->label($data, 'payment_method').'</td><td>'.e((string) $payment['method']).'</td></tr>';
        }

        if (($props['show_terms'] ?? true) && ! empty($payment['terms'])) {
            $rows[] = '<tr><td class="muted">'.$this->label($data, 'payment_terms').'</td><td>'.e((string) $payment['terms']).'</td></tr>';
        }

        return $rows === [] ? '' : '<div class="box"><div class="box-title">'.$this->label($data, 'bank_details').'</div><table class="bank">'.implode('', $rows).'</table></div>';
    }

    /**
     * The Swiss QR-bill payment slip (210 x 105 mm): receipt and payment part with the QR code, account, reference, currency, amount and debtor, under a
     * perforation line with scissors.
     *
     * @param  array<string, mixed>  $props
     * @param  array<string, mixed>  $data
     */
    private function swissQrBill(array $props, array $data): string
    {
        $qr = $data['qr'] ?? null;

        if (! is_array($qr)) {
            return '';
        }

        $reference = ! empty($qr['reference']) ? '<div class="qr-h">'.$this->label($data, 'qr_reference').'</div><div>'.e((string) $qr['reference']).'</div>' : '';
        $message = ! empty($qr['message']) ? '<div class="qr-h">'.$this->label($data, 'qr_additional_information').'</div><div>'.e((string) $qr['message']).'</div>' : '';
        $debtor = ! empty($qr['debtor_lines']) ? '<div class="qr-h">'.$this->label($data, 'qr_payable_by').'</div><div>'.$this->lines((array) $qr['debtor_lines']).'</div>' : '<div class="qr-h">'.$this->label($data, 'qr_payable_by_name').'</div><div class="qr-box"></div>';
        $account = '<div class="qr-h">'.$this->label($data, 'qr_account_payable_to').'</div><div>'.e((string) ($qr['iban'] ?? '')).'<br>'.$this->lines((array) ($qr['creditor_lines'] ?? [])).'</div>';
        $amounts = '<table class="qr-amount"><tr><td><div class="qr-h">'.$this->label($data, 'qr_currency').'</div>'.e((string) ($qr['currency'] ?? '')).'</td><td><div class="qr-h">'.$this->label($data, 'qr_amount').'</div>'.e((string) ($qr['amount'] ?? '')).'</td></tr></table>';

        $scissors = ($props['show_scissors'] ?? true) ? '<div class="qr-cut"><span>✂ '.$this->label($data, 'qr_separate_before_paying_in').'</span></div>' : '';
        $break = ($props['page_break_before'] ?? true) ? ' style="page-break-before:always"' : '';

        return '<div class="qr-slip"'.$break.'>'.$scissors.'<table class="qr-table"><tr>'
            .'<td class="qr-receipt"><div class="qr-title">'.$this->label($data, 'qr_receipt').'</div>'.$account.$reference.$debtor.$amounts.'<div class="qr-accept right">'.$this->label($data, 'qr_acceptance_point').'</div></td>'
            .'<td class="qr-part"><div class="qr-title">'.$this->label($data, 'qr_payment_part').'</div>'
            .'<table><tr><td class="qr-code"><img src="'.e((string) ($qr['image'] ?? '')).'" alt="" style="width:46mm;height:46mm">'.$amounts.'</td>'
            .'<td class="qr-info">'.$account.$reference.$message.$debtor.'</td></tr></table></td>'
            .'</tr></table></div>';
    }

    /**
     * @param  array<string, mixed>  $props
     * @param  array<string, mixed>  $data
     */
    private function footer(array $props, array $data, string $driver): string
    {
        $text = (string) ($props['text_key'] ?? '') !== '' ? $this->label($data, (string) $props['text_key']) : '';
        $custom = $this->sanitizer->html($this->engine->render((string) ($props['html'] ?? ''), $data));
        $branding = (string) ($data['branding']['footer'] ?? '');
        $html = '<div class="footer-text">'.$text.$custom.($branding !== '' ? '<div>'.e($branding).'</div>' : '').'</div>';

        if (($props['page_numbers'] ?? true) && $driver === 'dompdf') {
            $html .= '<div class="page-footer"><span class="page-number"></span></div>';
        }

        return $html;
    }
}
