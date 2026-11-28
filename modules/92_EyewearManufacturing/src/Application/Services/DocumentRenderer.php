<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Services;

use Barryvdh\DomPDF\Facade\Pdf;
use Modules\EyewearManufacturing\Domain\Enums\ComplianceFramework;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Models\ComplianceRecord;
use Modules\EyewearManufacturing\Models\StageTransfer;
use Picqer\Barcode\BarcodeGenerator;
use Picqer\Barcode\BarcodeGeneratorSVG;

/**
 * Printable documents of the vertical, in the language of the request: the declaration of conformity (MDR / PPE), the sheet of GS1-128 UDI
 * labels, the multilingual filter leaflet and the delivery note (DDT) of a stage transfer. Every text comes from lang/*\/eyewear.php.
 */
final class DocumentRenderer
{
    private const string STYLE = 'body{font-family:DejaVu Sans,sans-serif;font-size:11px;color:#222}h1{font-size:16px;margin:0 0 6px}h2{font-size:13px;margin:12px 0 4px}'
        .'table{border-collapse:collapse;width:100%}td,th{border:1px solid #bbb;padding:3px 5px;text-align:left;vertical-align:top}.note{color:#555;font-size:10px;margin-top:10px}'
        .'.label{display:inline-block;width:46%;margin:1.5%;border:1px solid #666;padding:6px;page-break-inside:avoid}.hr{font-family:DejaVu Sans Mono,monospace;font-size:10px}';

    public function declarationHtml(ComplianceRecord $record, string $locale): string
    {
        $t = static fn (string $key, array $replace = []): string => (string) __('eyewear.doc.'.$key, $replace, $locale);
        $declaration = $record->declaration;
        $mdr = $record->framework === ComplianceFramework::MDR_2017_745;
        $manufacturer = (array) ($declaration['manufacturer'] ?? []);
        $model = (array) ($declaration['model'] ?? []);
        $rows = ''
            .$this->row($t('manufacturer'), trim((string) ($manufacturer['name'] ?? '').' '.($manufacturer['vat_number'] ?? '')))
            .$this->row($t('model'), trim((string) ($model['brand'] ?? '').' '.($model['name'] ?? '').' ('.($model['code'] ?? '').')'))
            .$this->row($t('regulation'), (string) ($declaration['regulation'] ?? ''))
            .$this->row($t('standard'), $record->standard)
            .$this->row($t('route_label'), $t('route.'.($declaration['route'] ?? '')))
            .($mdr ? $this->row($t('basic_udi_di'), (string) ($declaration['basic_udi_di'] ?? '')).$this->row($t('eudamed'), (string) ($declaration['eudamed_reference'] ?? '—')) : $this->row($t('filter_categories'), implode(', ', (array) ($declaration['filter_categories'] ?? []))))
            .$this->row($t('origin'), (string) ($model['country_of_origin'] ?? ''))
            .$this->row($t('variants'), (string) ($declaration['variants'] ?? 0));

        return '<html><head><meta charset="utf-8"><style>'.self::STYLE.'</style></head><body>'
            .'<h1>'.e($t($mdr ? 'title_mdr' : 'title_ppe')).'</h1><p>'.e($t('number')).': <b>'.e($record->declaration_number).'</b> · '.e($record->issued_on->toDateString()).'</p>'
            .'<table>'.$rows.'</table><p>'.e($t($mdr ? 'statement_mdr' : 'statement_ppe')).'</p>'
            .'<p class="note">'.e($t('signature')).'</p></body></html>';
    }

    public function declarationPdf(ComplianceRecord $record, string $locale): string
    {
        return Pdf::loadHTML($this->declarationHtml($record, $locale))->setPaper('a4')->output();
    }

    public function labelsHtml(ComplianceRecord $record, string $locale): string
    {
        $t = static fn (string $key): string => (string) __('eyewear.doc.'.$key, [], $locale);
        $cards = '';

        foreach ($record->udi_labels as $label) {
            $cards .= '<div class="label"><b>'.e((string) $label['sku']).'</b><br>'
                .'<img src="'.$this->barcodeUri((string) $label['data']).'" height="40" style="max-width:100%"><br>'
                .'<span class="hr">'.e((string) $label['human_readable']).'</span><br>'
                .e($t('caliber')).': '.e((string) ($label['caliber'] ?? '')).' · '.e($t('colorway')).': '.e((string) ($label['colorway'] ?? '')).'</div>';
        }

        return '<html><head><meta charset="utf-8"><style>'.self::STYLE.'</style></head><body><h1>'.e($t('labels_title')).' — '.e($record->declaration_number).'</h1>'.$cards.'</body></html>';
    }

    public function labelsPdf(ComplianceRecord $record, string $locale): string
    {
        return Pdf::loadHTML($this->labelsHtml($record, $locale))->setPaper('a4')->output();
    }

    /**
     * @throws EyewearException leaflet_not_available, locale_not_supported
     */
    public function leafletHtml(ComplianceRecord $record, string $locale): string
    {
        $leaflet = $record->leaflet ?? throw EyewearException::because('leaflet_not_available');
        $content = $leaflet[$locale] ?? throw EyewearException::because('locale_not_supported', ['locale' => $locale]);
        $rows = '';

        foreach ((array) $content['categories'] as $category) {
            $rows .= '<tr><td>'.e((string) $category['category']).'</td><td>'.e((string) $category['name']).'</td><td>'.e((string) $category['transmission']).'</td><td>'.e((string) $category['usage']).'</td></tr>';
        }

        $warnings = '';

        foreach ((array) $content['warnings'] as $warning) {
            $warnings .= '<li>'.e((string) $warning).'</li>';
        }

        return '<html><head><meta charset="utf-8"><style>'.self::STYLE.'</style></head><body><h1>'.e((string) $content['title']).'</h1><p>'.e((string) $content['intro']).'</p>'
            .'<table><tr><th>'.e((string) __('eyewear.doc.category', [], $locale)).'</th><th>'.e((string) __('eyewear.doc.name', [], $locale)).'</th><th>'.e((string) __('eyewear.doc.transmission', [], $locale)).'</th><th>'.e((string) __('eyewear.doc.usage', [], $locale)).'</th></tr>'.$rows.'</table>'
            .'<ul>'.$warnings.'</ul></body></html>';
    }

    public function leafletPdf(ComplianceRecord $record, string $locale): string
    {
        return Pdf::loadHTML($this->leafletHtml($record, $locale))->setPaper('a4')->output();
    }

    public function transferHtml(StageTransfer $transfer, string $locale): string
    {
        $t = static fn (string $key, array $replace = []): string => (string) __('eyewear.doc.'.$key, $replace, $locale);
        $transfer->loadMissing(['lot.model', 'lot.colorway', 'lot.caliber', 'fromStage', 'toStage', 'fromContact', 'toContact']);
        $lot = $transfer->lot;
        $rows = ''
            .$this->row($t('lot'), (string) $lot?->reference)
            .$this->row($t('article'), trim((string) $lot?->model?->name.' '.$lot?->colorway?->code.' '.$lot?->caliber?->label))
            .$this->row($t('from'), trim((ContactLabel::of($transfer->fromContact) ?? '—').' · '.($transfer->fromStage !== null ? __('eyewear.stage.'.$transfer->fromStage->stage->value, [], $locale) : '')))
            .$this->row($t('to'), trim((ContactLabel::of($transfer->toContact) ?? '—').' · '.($transfer->toStage !== null ? __('eyewear.stage.'.$transfer->toStage->stage->value, [], $locale) : '')))
            .$this->row($t('quantity'), (string) $transfer->quantity)
            .$this->row($t('scrap'), (string) $transfer->scrap_quantity);

        return '<html><head><meta charset="utf-8"><style>'.self::STYLE.'</style></head><body><h1>'.e($t('ddt_title.'.$transfer->ddt_type->value)).' '.e((string) $transfer->ddt_number).'</h1>'
            .'<p>'.e((string) $transfer->issued_at?->toDateString()).'</p><table>'.$rows.'</table><p class="note">'.e($t('ddt_note.'.$transfer->ddt_type->value)).'</p></body></html>';
    }

    public function transferPdf(StageTransfer $transfer, string $locale): string
    {
        return Pdf::loadHTML($this->transferHtml($transfer, $locale))->setPaper('a4')->output();
    }

    private function barcodeUri(string $data): string
    {
        return 'data:image/svg+xml;base64,'.base64_encode((new BarcodeGeneratorSVG)->getBarcode($data, BarcodeGenerator::TYPE_CODE_128, 2, 40));
    }

    private function row(string $label, string $value): string
    {
        return '<tr><th>'.e($label).'</th><td>'.e($value).'</td></tr>';
    }
}
