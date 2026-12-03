<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use Carbon\CarbonImmutable;
use Modules\TaxPaymentCompliance\Domain\Enums\RavvedimentoTier;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\InterestRatePeriod;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\SanctionTierRule;
use Modules\TaxPaymentCompliance\Models\LegalInterestRate;
use Modules\TaxPaymentCompliance\Models\RavvedimentoTierRule;
use Modules\TaxPaymentCompliance\Models\SwissAuthorityRule;
use Modules\TaxPaymentCompliance\Models\TaxCode;

/** Read access to the seeded reference tables: codici tributo, legal interest rates, ravvedimento bands and Swiss authority rules. */
final class TaxReferenceRepository
{
    /**
     * @return array<string, array<string, mixed>> tax code => catalogue entry
     */
    public function catalog(): array
    {
        $entries = [];

        foreach (TaxCode::query()->where('is_active', true)->orderBy('tenant_id')->get() as $code) {
            $entries[(string) $code->code] = $code->toArray();
        }

        return $entries;
    }

    /**
     * @return array<string, mixed>
     */
    public function taxCode(string $code): array
    {
        return $this->catalog()[$code] ?? throw TaxPaymentRuleViolation::because('TAX_CODE_UNKNOWN', ['code' => $code], 404);
    }

    /**
     * @return list<InterestRatePeriod>
     */
    public function legalRates(): array
    {
        return LegalInterestRate::query()->orderBy('valid_from')->get()
            ->map(static fn (LegalInterestRate $rate): InterestRatePeriod => new InterestRatePeriod(
                CarbonImmutable::parse($rate->valid_from),
                $rate->valid_to === null ? null : CarbonImmutable::parse($rate->valid_to),
                (float) $rate->annual_percent,
            ))->values()->all();
    }

    /**
     * Bands of the sanction regime in force on the date of the violation (the original due date).
     *
     * @return array{regime: string, base_percent: float, rules: list<SanctionTierRule>}
     */
    public function tierRules(CarbonImmutable $violationDate): array
    {
        $day = $violationDate->toDateString();
        $rows = RavvedimentoTierRule::query()
            ->where(static fn ($query) => $query->whereNull('violation_from')->orWhere('violation_from', '<=', $day))
            ->where(static fn ($query) => $query->whereNull('violation_to')->orWhere('violation_to', '>=', $day))
            ->orderBy('min_days')
            ->get();

        if ($rows->isEmpty()) {
            throw TaxPaymentRuleViolation::because('RAVV_NO_REGIME', ['date' => $day]);
        }

        return [
            'regime' => (string) $rows->first()->regime,
            'base_percent' => (float) $rows->first()->base_sanction_percent,
            'rules' => $rows->map(static fn (RavvedimentoTierRule $row): SanctionTierRule => new SanctionTierRule(
                (string) $row->code,
                RavvedimentoTier::from((string) $row->tier),
                (int) $row->min_days,
                $row->max_days === null ? null : (int) $row->max_days,
                $row->percent_per_day,
                $row->fixed_percent,
            ))->values()->all(),
        ];
    }

    /**
     * The statutory rule of an authority level for a tax year; a canton specific rule wins over the federal one.
     */
    public function swissRule(string $authorityLevel, ?string $canton, ?string $vatMethod, int $taxYear): SwissAuthorityRule
    {
        $rules = SwissAuthorityRule::query()
            ->where('authority_level', $authorityLevel)
            ->where('tax_year_from', '<=', $taxYear)
            ->where(static fn ($query) => $query->whereNull('tax_year_to')->orWhere('tax_year_to', '>=', $taxYear))
            ->when($vatMethod !== null && $vatMethod !== 'not_applicable', static fn ($query) => $query->where('vat_method', $vatMethod))
            ->get();

        $rule = $rules->firstWhere('canton_code', $canton) ?? $rules->firstWhere('canton_code', null) ?? $rules->first();

        return $rule ?? throw TaxPaymentRuleViolation::because('CH_RULE_MISSING', ['authority' => $authorityLevel, 'canton' => (string) $canton], 404);
    }
}
