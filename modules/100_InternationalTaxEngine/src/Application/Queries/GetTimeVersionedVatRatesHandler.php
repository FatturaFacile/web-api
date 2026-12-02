<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

use Modules\InternationalTaxEngine\Application\Services\TaxEngineDictionary;
use Modules\InternationalTaxEngine\Domain\Services\EuCountries;
use Modules\InternationalTaxEngine\Models\VatCode;
use Modules\InternationalTaxEngine\Models\VatRateInterval;

final readonly class GetTimeVersionedVatRatesHandler
{
    public function __construct(private TaxEngineDictionary $dictionary) {}

    /**
     * @return list<array<string, mixed>>
     */
    public function handle(GetTimeVersionedVatRatesQuery $query): array
    {
        $locale = $this->dictionary->language($query->locale);
        $codes = VatCode::query()->with(['intervals', 'translations'])->orderBy('country_jurisdiction')->orderBy('sort_order')->orderBy('code');

        if ($query->country !== null && $query->country !== '') {
            $country = strtoupper($query->country);
            $country === 'EU-27' || $country === 'EU' ? $codes->whereIn('country_jurisdiction', EuCountries::MEMBERS) : $codes->where('country_jurisdiction', $country);
        }

        if ($query->category !== null && $query->category !== '') {
            $codes->where('tax_category', $query->category);
        }

        $rows = [];
        $seen = [];

        // A code of the company replaces the global code with the same code string.
        foreach ($codes->get()->sortByDesc(static fn (VatCode $code): int => $code->tenant_id === null ? 0 : 1) as $code) {
            if (isset($seen[$code->code])) {
                continue;
            }

            $seen[$code->code] = true;
            $names = $code->translations->pluck('name', 'locale');
            $name = (string) ($names[$locale] ?? $names['en'] ?? $code->code);

            if ($query->search !== null && $query->search !== '' && ! str_contains(mb_strtolower($code->code.' '.$name), mb_strtolower($query->search))) {
                continue;
            }

            $translation = $code->translations->firstWhere('locale', $locale) ?? $code->translations->firstWhere('locale', 'en');
            $active = $query->onDate === null ? null : $code->intervals->first(static fn (VatRateInterval $interval): bool => $interval->valid_from_date->toDateString() <= $query->onDate
                && ($interval->valid_to_date === null || $interval->valid_to_date->toDateString() >= $query->onDate));

            if ($query->onDate !== null && $active === null) {
                continue;
            }

            $rows[] = [
                'id' => (string) $code->id,
                'code' => $code->code,
                'country_jurisdiction' => $code->country_jurisdiction,
                'tax_category' => $code->tax_category->value,
                'is_active' => $code->is_active,
                'is_global' => $code->tenant_id === null,
                'name' => $name,
                'description' => $translation?->description,
                'mandatory_invoice_legal_wording' => $translation?->mandatory_invoice_legal_wording,
                'translations' => $code->translations->map(static fn ($row): array => [
                    'locale' => $row->locale, 'name' => $row->name, 'description' => $row->description, 'mandatory_invoice_legal_wording' => $row->mandatory_invoice_legal_wording,
                ])->values()->all(),
                'rate_on_date' => $active === null ? null : (string) $active->percentage_rate,
                'intervals' => $code->intervals->map(static fn (VatRateInterval $interval): array => [
                    'id' => (string) $interval->id,
                    'valid_from_date' => $interval->valid_from_date->toDateString(),
                    'valid_to_date' => $interval->valid_to_date?->toDateString(),
                    'percentage_rate' => (string) $interval->percentage_rate,
                    'estv_form_code_ch' => $interval->estv_form_code_ch,
                    'sdi_natura_code_it' => $interval->sdi_natura_code_it,
                    'is_global' => $interval->tenant_id === null,
                ])->values()->all(),
            ];
        }

        usort($rows, static fn (array $a, array $b): int => [$a['country_jurisdiction'], $a['code']] <=> [$b['country_jurisdiction'], $b['code']]);

        return $rows;
    }
}
