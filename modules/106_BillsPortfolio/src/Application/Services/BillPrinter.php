<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Barryvdh\DomPDF\Facade\Pdf;
use Illuminate\Support\Facades\App;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\AmountInWords;
use Modules\BillsPortfolio\Models\BillDiscountListItem;

/**
 * The printable documents of the portfolio: the promissory note or draft form (Modulo Cambiale) with all the statutory fields, and the presentation
 * list (distinta) for the bank, as PDF and as CSV. Texts come from the lang file `bills_portfolio` in the language asked for.
 */
final class BillPrinter
{
    private const array LANGUAGES = ['it', 'de', 'fr', 'en'];

    public function __construct(private readonly EffectRegistry $registry, private readonly DiscountListService $lists, private readonly TenantContext $tenantContext) {}

    /**
     * The form of a pagherò, an accepted draft or a payable bill (cheques have no form to print).
     */
    public function bill(string $effectId, ?string $language = null): string
    {
        $effect = $this->registry->find($effectId);

        if ($effect->effect_type->isCheck()) {
            throw PortfolioException::because('print_only_bills');
        }

        return $this->withLanguage($language, function (string $lang) use ($effect): string {
            $tenant = $this->tenantContext->getTenant();
            $e = static fn (?string $value): string => htmlspecialchars((string) $value, ENT_QUOTES, 'UTF-8');
            $t = static fn (string $key, array $replace = []): string => __('bills_portfolio.bill_form.'.$key, $replace);
            $party = $effect->effect_type === EffectType::CAMBIALE_PASSIVA ? $effect->supplier : $effect->customer;
            $partyName = $effect->drawee_name ?: $this->nameOf($party);
            $country = strtoupper((string) ($tenant->country ?? 'IT'));
            $iban = $effect->iban ?? '';
            $coordinates = $effect->abi !== null || $effect->cab !== null ? 'ABI '.$effect->abi.' / CAB '.$effect->cab : ($effect->swiss_iid !== null ? 'IID '.$effect->swiss_iid : '');
            $title = $t('title_'.match ($effect->effect_type) {
                EffectType::PAGHERO => 'pagaro',
                EffectType::TRATTA_ACCETTATA => 'tratta',
                default => 'passive',
            });

            $rows = [
                [$t('protocol'), $effect->protocol_number.' · '.$effect->effect_number],
                [$t('place_date'), trim(($effect->payment_place ? $effect->payment_place.', ' : '').$effect->issue_date->format('d/m/Y'))],
                [$t('due_date'), $effect->due_date->format('d/m/Y')],
                [$t('amount_figures'), $effect->currency.' '.number_format((float) $effect->amount, 2, ',', '.')],
                [$t('amount_words'), AmountInWords::of((string) $effect->amount, $lang).' '.$effect->currency],
                [$t('pay_to'), $effect->payee_name ?: (string) ($tenant->legal_name ?? '')],
                [$t('debtor'), $partyName.($party?->vat_number ? ' — '.$t('vat').' '.$party->vat_number : '')],
                [$t('domicile'), trim((string) $effect->domicile_bank_name.' '.$coordinates)],
                [$t('iban_bic'), trim($iban.' '.(string) $effect->bic)],
                [$t('drawer'), $effect->drawer_name ?: (string) ($tenant->legal_name ?? '')],
            ];

            $clause = $t('clause_'.($effect->effect_type === EffectType::PAGHERO ? 'pagaro' : ($effect->effect_type === EffectType::TRATTA_ACCETTATA ? 'tratta' : 'passive')));
            $html = '<html><head><meta charset="utf-8"><style>body{font-family:DejaVu Sans,sans-serif;font-size:12px}h2{margin:0 0 12px}td{padding:6px 8px;border-bottom:1px solid #ccc;vertical-align:top}.box{border:1px solid #000;padding:8px;margin-top:16px;width:60%}</style></head><body>'
                .'<h2>'.$e($title).'</h2><table width="100%">';

            foreach ($rows as [$label, $value]) {
                $html .= '<tr><td width="30%"><b>'.$e($label).'</b></td><td>'.$e($value).'</td></tr>';
            }

            $html .= '</table><p>'.$e($clause).'</p>';

            if ($effect->effect_type->bearsStampDuty()) {
                $html .= '<div class="box"><b>'.$e($t('stamp_box')).'</b><br>'.$e($t('stamp_rate')).': '.$e(number_format((float) $effect->stamp_rate_per_mille, 3, ',', '.')).' ‰<br>'
                    .$e($t('stamp_expected')).': '.$e($effect->currency.' '.number_format((float) $effect->stamp_duty_expected, 2, ',', '.')).'<br>'
                    .$e($t('stamp_declared')).': '.$e($effect->stamp_duty_declared === null ? '—' : $effect->currency.' '.number_format((float) $effect->stamp_duty_declared, 2, ',', '.')).'<br>'
                    .$e($t('stamp_status')).': '.$e(__('bills_portfolio.stamp_statuses.'.$effect->stamp_duty_status->value)).'</div>';
            }

            if ($country === 'CH') {
                $html .= '<p>'.$e($t('legal_ch')).'</p>';
            }

            $html .= '<p style="margin-top:50px">'.$e($t('signature_drawer')).': ____________________ &nbsp;&nbsp; '.$e($effect->effect_type === EffectType::TRATTA_ACCETTATA ? $t('signature_drawee') : $t('signature_debtor')).': ____________________</p></body></html>';

            return Pdf::loadHTML($html)->setPaper('a4')->output();
        });
    }

    /**
     * The presentation list (distinta) for the bank.
     */
    public function listPdf(string $listId, ?string $language = null): string
    {
        $list = $this->lists->find($listId);

        return $this->withLanguage($language, function (string $lang) use ($list): string {
            $e = static fn (?string $value): string => htmlspecialchars((string) $value, ENT_QUOTES, 'UTF-8');
            $t = static fn (string $key): string => __('bills_portfolio.list_form.'.$key);
            $money = static fn (string $amount): string => number_format((float) $amount, 2, ',', '.');
            $tenant = $this->tenantContext->getTenant();
            $bank = $list->bankAccount;

            $html = '<html><head><meta charset="utf-8"><style>body{font-family:DejaVu Sans,sans-serif;font-size:10px}td,th{padding:4px 6px;border-bottom:1px solid #ccc;text-align:left}.r{text-align:right}</style></head><body>'
                .'<h2>'.$e($t('title_'.$list->list_type->value)).' '.$e($list->list_number).'</h2>'
                .'<p>'.$e((string) ($tenant->legal_name ?? '')).'<br>'.$e($t('bank')).': '.$e((string) ($bank?->getAttribute('bank_name'))).' '.$e((string) ($bank?->getAttribute('iban'))).'<br>'
                .$e($t('date')).': '.$e($list->presentation_date->format('d/m/Y')).($list->value_date !== null ? ' · '.$e($t('value_date')).': '.$e($list->value_date->format('d/m/Y')) : '').'</p>'
                .'<table width="100%"><tr><th>'.$e($t('protocol')).'</th><th>'.$e($t('number')).'</th><th>'.$e($t('drawee')).'</th><th>'.$e($t('due')).'</th><th class="r">'.$e($t('nominal')).'</th><th class="r">'.$e($t('days')).'</th><th class="r">'.$e($t('interest')).'</th><th class="r">'.$e($t('commission')).'</th><th class="r">'.$e($t('net')).'</th></tr>';

            foreach ($this->lists->rows($list) as $item) {
                $effect = $item->effect;
                $html .= '<tr><td>'.$e($effect?->protocol_number).'</td><td>'.$e($effect?->effect_number).'</td><td>'.$e($effect?->drawee_name ?: $this->nameOf($effect?->customer)).'</td><td>'.$e($item->due_date->format('d/m/Y')).'</td>'
                    .'<td class="r">'.$money((string) $item->nominal_amount).'</td><td class="r">'.$item->bank_days.'</td><td class="r">'.$money((string) $item->interest_amount).'</td><td class="r">'.$money((string) $item->commission_amount).'</td><td class="r">'.$money((string) $item->net_amount).'</td></tr>';
            }

            $html .= '<tr><th colspan="4">'.$e($t('total')).' ('.(int) $list->effects_count.')</th><th class="r">'.$money((string) $list->total_nominal_amount).'</th><th class="r">'.$money((string) $list->average_bank_days).'</th><th class="r">'.$money((string) $list->discount_interest_amount).'</th><th class="r">'.$money((string) $list->collection_commission_amount).'</th><th class="r">'.$money((string) $list->net_proceeds_amount).'</th></tr></table>'
                .'<p style="margin-top:40px">'.$e($t('signature_company')).': ____________________ &nbsp;&nbsp; '.$e($t('signature_bank')).': ____________________</p></body></html>';

            return Pdf::loadHTML($html)->setPaper('a4', 'landscape')->output();
        });
    }

    /**
     * The same list as CSV (semicolon separated, UTF-8 with BOM) for the home banking upload.
     */
    public function listCsv(string $listId): string
    {
        $list = $this->lists->find($listId);
        $handle = fopen('php://temp', 'r+');
        fwrite($handle, "\xEF\xBB\xBF");
        fputcsv($handle, ['list_number', 'list_type', 'presentation_date', 'protocol_number', 'effect_number', 'effect_type', 'drawee', 'due_date', 'nominal_amount', 'bank_days', 'interest_amount', 'commission_amount', 'net_amount', 'currency'], ';');

        /** @var BillDiscountListItem $item */
        foreach ($this->lists->rows($list) as $item) {
            $effect = $item->effect;
            fputcsv($handle, [
                $list->list_number, $list->list_type->value, $list->presentation_date->toDateString(), $effect?->protocol_number, $effect?->effect_number, $effect?->effect_type->value,
                $effect?->drawee_name ?: $this->nameOf($effect?->customer), $item->due_date->toDateString(), (string) $item->nominal_amount, $item->bank_days,
                (string) $item->interest_amount, (string) $item->commission_amount, (string) $item->net_amount, $list->currency,
            ], ';');
        }

        rewind($handle);
        $csv = (string) stream_get_contents($handle);
        fclose($handle);

        return $csv;
    }

    private function nameOf(?Contact $contact): string
    {
        if ($contact === null) {
            return '';
        }

        return (string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name));
    }

    /**
     * @template T
     *
     * @param  callable(string): T  $callback
     * @return T
     */
    private function withLanguage(?string $language, callable $callback): mixed
    {
        $lang = in_array($language, self::LANGUAGES, true) ? (string) $language : (string) config('bills_portfolio.form_language', 'it');
        $previous = App::getLocale();
        App::setLocale($lang);

        try {
            return $callback($lang);
        } finally {
            App::setLocale($previous);
        }
    }
}
