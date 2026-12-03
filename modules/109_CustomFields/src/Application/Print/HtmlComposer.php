<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Print;

/**
 * Composes the HTML page of a template: page setup (format, orientation, margins), fonts, brand palette, the base stylesheet, the sanitised custom CSS and
 * the rendered blocks in order. The same HTML is printed by headless Chromium or by dompdf and shown by the preview.
 */
final class HtmlComposer
{
    private const array PAGE_SIZES = ['A4' => 'A4', 'A5' => 'A5', 'Letter' => 'letter', 'Legal' => 'legal'];

    public function __construct(
        private readonly BlockRenderer $blocks,
        private readonly HtmlSanitizer $sanitizer,
    ) {}

    /**
     * @param  array<string, mixed>  $template  page_format, orientation, margins, fonts, palette, blocks, custom_css
     * @param  array<string, mixed>  $data
     */
    public function compose(array $template, array $data, string $driver): string
    {
        $margins = array_replace(['top' => 15, 'right' => 15, 'bottom' => 18, 'left' => 15], array_filter((array) ($template['margins'] ?? []), is_numeric(...)));
        $fonts = (array) ($template['fonts'] ?? []);
        $palette = array_replace(['primary' => '#1d4ed8', 'secondary' => '#cbd5e1', 'accent' => '#0f172a'], array_filter((array) ($template['palette'] ?? []), static fn (mixed $color): bool => is_string($color) && preg_match('/^#[0-9a-fA-F]{6}$/', $color) === 1));
        $branding = (array) ($data['branding'] ?? []);

        foreach (['primary' => 'primary_color', 'secondary' => 'secondary_color'] as $key => $brandKey) {
            if (empty($template['palette'][$key]) && isset($branding[$brandKey]) && preg_match('/^#[0-9a-fA-F]{6}$/', (string) $branding[$brandKey]) === 1) {
                $palette[$key] = $branding[$brandKey];
            }
        }

        $size = self::PAGE_SIZES[(string) ($template['page_format'] ?? 'A4')] ?? 'A4';
        $orientation = ($template['orientation'] ?? 'portrait') === 'landscape' ? 'landscape' : 'portrait';
        $body = $this->family((string) ($fonts['body'] ?? ''), 'Helvetica');
        $heading = $this->family((string) ($fonts['heading'] ?? ''), $body);
        $fontSize = is_numeric($fonts['size'] ?? null) ? (float) $fonts['size'] : 9.5;
        $html = '';

        foreach ((array) ($template['blocks'] ?? []) as $block) {
            if (is_array($block) && isset($block['type'])) {
                $html .= $this->blocks->render($block, $data, $driver);
            }
        }

        $margin = sprintf('%smm %smm %smm %smm', (float) $margins['top'], (float) $margins['right'], (float) $margins['bottom'], (float) $margins['left']);
        $imports = '';

        // Web fonts: only the Google Fonts host, only family names that match the font pattern, and only where the engine can fetch them (Chromium).
        if ($driver === 'chromium' && ($fonts['source'] ?? '') === 'google') {
            foreach (array_unique(array_filter([(string) ($fonts['body'] ?? ''), (string) ($fonts['heading'] ?? '')], static fn (string $name): bool => preg_match('/^[A-Za-z0-9 \-]{1,60}$/', $name) === 1)) as $name) {
                $imports .= "@import url('https://fonts.googleapis.com/css2?family=".rawurlencode($name).":wght@400;700&display=swap');";
            }
        }

        $pageNumbers = $driver === 'chromium' ? '@page{@bottom-center{content:counter(page) " / " counter(pages);font-size:8pt;color:#64748b}}' : '';

        return '<!DOCTYPE html><html lang="'.e((string) ($data['_language'] ?? 'en')).'"><head><meta charset="utf-8"><title>'.e((string) ($data['document']['number'] ?? '')).'</title><style>'
            .$imports.'@page{size:'.$size.' '.$orientation.';margin:'.$margin.'}'.$pageNumbers
            .':root{--primary:'.$palette['primary'].';--secondary:'.$palette['secondary'].';--accent:'.$palette['accent'].'}'
            .'*{box-sizing:border-box}body{margin:0;font-family:'.$body.';font-size:'.$fontSize.'pt;color:var(--accent);line-height:1.35}'
            .'h1,h2,h3,.company-name,.box-title,.qr-title{font-family:'.$heading.';color:var(--primary)}'
            .'table{width:100%;border-collapse:collapse}td,th{vertical-align:top;padding:1.2mm 1.5mm}.left{text-align:left}.right{text-align:right}.muted{color:#64748b}'
            .'.block{margin-bottom:4mm}.company-name{font-size:16pt;font-weight:700}.box{border:1px solid var(--secondary);border-radius:2mm;padding:3mm}.box-title{font-size:8pt;text-transform:uppercase;letter-spacing:.04em;margin-bottom:1.5mm}'
            .'table.lines th{background:var(--primary);color:#fff;font-size:8pt;text-transform:uppercase}table.lines td{border-bottom:1px solid var(--secondary)}table.lines tr.zebra td{background:#f8fafc}table.lines tr.subtotal td{font-weight:700;border-top:2px solid var(--primary)}'
            .'table.totals{width:60mm;margin-left:auto}table.totals tr.strong td{font-weight:700;border-top:2px solid var(--primary);font-size:11pt}table.meta{width:70mm;margin-left:auto}'
            .'.qr-slip{width:210mm;height:105mm;border-top:1px dashed #000;position:relative;font-size:8pt;font-family:Helvetica,Arial,sans-serif;color:#000}.qr-cut{position:absolute;top:-4mm;left:0;right:0;text-align:center;font-size:7pt;line-height:1}.qr-cut span{background:#fff;padding:0 2mm}'
            .'.qr-table{height:105mm}.qr-receipt{width:62mm;border-right:1px dashed #000;padding:5mm}.qr-part{padding:5mm}.qr-title{font-size:11pt;font-weight:700;color:#000;margin-bottom:3mm}.qr-h{font-size:6pt;font-weight:700;margin-top:2.5mm}.qr-code{width:56mm}.qr-info{padding-left:5mm}.qr-box{height:14mm;border:1px solid #000}.qr-accept{margin-top:4mm;font-size:6pt;font-weight:700}.qr-amount td{padding:0 4mm 0 0}'
            .'.page-footer{position:fixed;bottom:-12mm;left:0;right:0;text-align:center;font-size:8pt;color:#64748b}.page-number:before{content:counter(page)}.footer-text{font-size:8pt;color:#64748b;text-align:center}'
            .$this->sanitizer->css((string) ($template['custom_css'] ?? ''))
            .'</style></head><body>'.$html.'</body></html>';
    }

    private function family(string $name, string $fallback): string
    {
        if ($name === '' || preg_match('/^[A-Za-z0-9 \-]{1,60}$/', $name) !== 1) {
            return $fallback.', Arial, sans-serif';
        }

        return '"'.$name.'", '.$fallback.', Arial, sans-serif';
    }
}
