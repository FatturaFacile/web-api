<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Services;

use Modules\InternationalTaxEngine\Domain\Contracts\VatRateCatalog;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxTreatment;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;
use Modules\InternationalTaxEngine\Domain\ValueObjects\VatCodeData;

/**
 * Turns a resolved treatment into the API payload: the matched rule with its explanation, the decision trace, the codes and ciphers, the wording in the
 * requested and in the document language, the calculated lines and the threshold status.
 */
final class TaxTreatmentPresenter
{
    public function __construct(private readonly VatRateCatalog $catalog, private readonly TaxEngineDictionary $dictionary) {}

    /**
     * @return array<string, mixed>
     */
    public function present(TaxDeterminationInput $input, TaxTreatment $treatment, ThresholdState $state, string $strategy): array
    {
        $rule = $treatment->match->rule;
        $locale = $this->dictionary->language($input->locale);
        $documentLocale = $this->dictionary->language($input->documentLocale ?? $input->locale);
        $interval = $this->catalog->intervalAt($treatment->rateVatCode, $input->supplyDate());
        $first = $treatment->proRata->lines[0];

        $explanation = strtr($rule->explanation($locale), [
            '{seller}' => $input->sellerCountry,
            '{ship_from}' => $input->shipFromCountry,
            '{ship_to}' => $input->shipToCountry,
            '{code}' => $treatment->vatCode->code,
            '{rate}' => $first->ratePercent,
            '{natura}' => $treatment->sdiNaturaCode ?? '-',
            '{estv}' => $treatment->estvFormCode ?? '-',
        ]);

        return [
            'matched_rule' => [
                'id' => $rule->id,
                'key' => $rule->key,
                'priority_order' => $rule->priority,
                'name' => $rule->name($locale),
                'explanation' => $explanation,
                'regime' => $treatment->regime,
            ],
            'strategy' => $strategy,
            'decision_trace' => $treatment->match->trace,
            'vat_code' => $this->code($treatment->vatCode, $locale),
            'rate_vat_code' => $this->code($treatment->rateVatCode, $locale),
            'active_rate_interval' => $interval?->toArray(),
            'sdi_natura_code_it' => $treatment->sdiNaturaCode,
            'estv_form_code_ch' => $treatment->estvFormCode,
            'destination_country' => $treatment->destinationCountry,
            'mandatory_invoice_legal_wording' => [
                'requested' => ['locale' => $locale, 'text' => $this->wording($treatment, $locale)],
                'document' => ['locale' => $documentLocale, 'text' => $this->wording($treatment, $documentLocale)],
                'all' => $treatment->legalWordings,
            ],
            'flags' => $treatment->flags,
            'warnings' => $this->messages($treatment->warnings, 'WARN', $locale),
            'notes' => $this->messages($treatment->notes, 'NOTE', $locale),
            'thresholds' => $state->toArray(),
            'is_pro_rata_split' => $treatment->proRata->isSplit,
            'pro_rata' => $treatment->proRata->toArray(),
            'line_items' => array_map(static fn ($line): array => $line->toArray(), $treatment->proRata->lines),
            'totals' => [
                'net_amount' => $treatment->proRata->totalNet,
                'vat_amount' => $treatment->proRata->totalVat,
                'gross_amount' => $treatment->proRata->totalGross,
                'currency' => $input->currency,
            ],
        ];
    }

    /**
     * @return array{code: string, name: string, country: string, tax_category: string}
     */
    private function code(VatCodeData $code, string $locale): array
    {
        return ['code' => $code->code, 'name' => $code->name($locale), 'country' => $code->country, 'tax_category' => $code->category->value];
    }

    private function wording(TaxTreatment $treatment, string $locale): ?string
    {
        return $treatment->legalWordings[$locale] ?? $treatment->legalWordings['en'] ?? null;
    }

    /**
     * @param  list<string>  $codes
     * @return list<array{code: string, message: string}>
     */
    private function messages(array $codes, string $family, string $locale): array
    {
        return array_map(
            fn (string $code): array => ['code' => $code, 'message' => $this->dictionary->text('TAXENG.'.$family.'.'.$code, $locale)],
            $codes,
        );
    }
}
