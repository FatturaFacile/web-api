<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Services;

use Carbon\CarbonImmutable;
use Modules\InternationalTaxEngine\Domain\Contracts\VatRateCatalog;
use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RateInterval;
use Modules\InternationalTaxEngine\Domain\ValueObjects\VatCodeData;
use Modules\InternationalTaxEngine\Models\VatCode;
use Modules\InternationalTaxEngine\Models\VatRateInterval;

/**
 * The VAT code catalogue over the database: the global reference rows plus the company's own rows. A code of the company replaces the global code with
 * the same code string (the company overrides a rate with its own copy of the history), so a code is looked up once per request and per code string.
 */
final class EloquentVatRateCatalog implements VatRateCatalog
{
    /** @var array<string, VatCodeData>|null */
    private ?array $codes = null;

    public function codeByCode(string $code): ?VatCodeData
    {
        return $this->loaded()[$code] ?? null;
    }

    public function codeFor(string $country, TaxCategory $category): ?VatCodeData
    {
        $candidates = array_filter($this->loaded(), static fn (VatCodeData $code): bool => $code->country === strtoupper($country) && $code->category === $category);

        if ($candidates === []) {
            return null;
        }

        usort($candidates, static fn (VatCodeData $a, VatCodeData $b): int => [$a->sortOrder, $a->code] <=> [$b->sortOrder, $b->code]);

        return $candidates[0];
    }

    public function intervalsOverlapping(VatCodeData $code, CarbonImmutable $from, CarbonImmutable $to): array
    {
        return VatRateInterval::query()
            ->where('vat_code_id', $code->id)
            ->whereDate('valid_from_date', '<=', $to->toDateString())
            ->where(static fn ($query) => $query->whereNull('valid_to_date')->orWhereDate('valid_to_date', '>=', $from->toDateString()))
            ->orderBy('valid_from_date')
            ->get()
            ->map(fn (VatRateInterval $interval): RateInterval => $this->interval($code, $interval))
            ->values()
            ->all();
    }

    public function intervalAt(VatCodeData $code, CarbonImmutable $date): ?RateInterval
    {
        return $this->intervalsOverlapping($code, $date, $date)[0] ?? null;
    }

    /**
     * @return array<string, VatCodeData>
     */
    private function loaded(): array
    {
        if ($this->codes !== null) {
            return $this->codes;
        }

        $codes = [];

        // Global rows first, so the rows of the company overwrite them.
        $rows = VatCode::query()->with('translations')->where('is_active', true)->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')->get();

        foreach ($rows as $row) {
            $names = [];
            $wordings = [];

            foreach ($row->translations as $translation) {
                $names[$translation->locale] = $translation->name;

                if ($translation->mandatory_invoice_legal_wording !== null && $translation->mandatory_invoice_legal_wording !== '') {
                    $wordings[$translation->locale] = $translation->mandatory_invoice_legal_wording;
                }
            }

            $codes[$row->code] = new VatCodeData((string) $row->id, $row->code, $row->country_jurisdiction, $row->tax_category, $row->sort_order, $names, $wordings);
        }

        return $this->codes = $codes;
    }

    private function interval(VatCodeData $code, VatRateInterval $interval): RateInterval
    {
        return new RateInterval(
            (string) $interval->id,
            $code->code,
            CarbonImmutable::parse($interval->valid_from_date->toDateString()),
            $interval->valid_to_date === null ? null : CarbonImmutable::parse($interval->valid_to_date->toDateString()),
            (string) $interval->percentage_rate,
            $interval->estv_form_code_ch,
            $interval->sdi_natura_code_it,
        );
    }
}
