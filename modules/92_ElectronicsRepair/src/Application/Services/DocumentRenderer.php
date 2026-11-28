<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Services;

use Barryvdh\DomPDF\Facade\Pdf;
use Modules\ElectronicsRepair\Models\BuybackRecord;

/**
 * Printable private purchase deed of a bought-in used device, in the language of the request. Every text comes from lang/*\/erepair.php.
 */
final class DocumentRenderer
{
    public function deedHtml(BuybackRecord $record, string $locale, string $buyerName): string
    {
        $t = static fn (string $key, array $replace = []): string => (string) __('erepair.pdf.'.$key, $replace, $locale);
        $money = static fn (mixed $value): string => number_format((float) $value, 2, '.', "'");
        $rows = '';

        foreach ([
            'seller' => $record->seller_name,
            'tax_code' => (string) $record->seller_tax_code,
            'document' => (string) $record->seller_document,
            'address' => (string) $record->seller_address,
            'device' => trim((string) $record->device_brand.' '.(string) $record->device_model),
            'imei' => $record->imei_or_serial,
            'condition' => (string) __('erepair.condition.'.$record->condition->value, [], $locale),
            'price' => $money($record->purchase_price).' '.$record->currency,
            'regime' => $t('regime.'.$record->vat_regime),
            'purpose' => (string) __('erepair.purpose.'.$record->purpose->value, [], $locale),
        ] as $label => $value) {
            $rows .= '<tr><td class="l">'.e($t('label.'.$label)).'</td><td>'.e($value).'</td></tr>';
        }

        return '<html><head><meta charset="utf-8"><style>body{font-family:DejaVu Sans,sans-serif;font-size:12px;color:#222}h1{font-size:17px}'
            .'td{padding:4px 6px;border-bottom:1px solid #ddd;vertical-align:top}.l{width:35%;color:#555}.sign{margin-top:48px}.note{margin-top:14px;font-size:10px;color:#555}</style></head><body>'
            .'<h1>'.e($t('deed_title')).' '.e($record->deed_number).'</h1>'
            .'<p>'.e($t('deed_intro', ['buyer' => $buyerName, 'date' => $record->purchased_at->toDateString()])).'</p>'
            .'<table>'.$rows.'</table>'
            .'<p class="note">'.e($t('deed_declaration')).'</p>'
            .'<table class="sign"><tr><td>'.e($t('signature_seller')).'<br><br>______________________</td><td>'.e($t('signature_buyer')).'<br><br>______________________</td></tr></table>'
            .'</body></html>';
    }

    public function deedPdf(BuybackRecord $record, string $locale, string $buyerName): string
    {
        return Pdf::loadHTML($this->deedHtml($record, $locale, $buyerName))->setPaper('a4')->output();
    }
}
