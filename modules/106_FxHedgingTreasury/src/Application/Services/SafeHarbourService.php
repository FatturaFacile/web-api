<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Compliance\RateCheckInput;
use Modules\FxHedgingTreasury\Domain\Compliance\SafeHarbourVerdict;
use Modules\FxHedgingTreasury\Domain\Enums\FinancingCategory;
use Modules\FxHedgingTreasury\Domain\Enums\Jurisdiction;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourDirection;
use Modules\FxHedgingTreasury\Domain\Enums\SafeHarbourStatus;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\Services\RateRuleCalculator;
use Modules\FxHedgingTreasury\Models\ComplianceFinding;
use Modules\FxHedgingTreasury\Models\EstvSafeHarbourRate;
use Modules\FxHedgingTreasury\Models\GroupCashPoolParticipant;
use Modules\FxHedgingTreasury\Models\GroupCashPoolStructure;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * ESTV / AFC safe harbour rates and the validation of the intercompany interest rates of a cash pool against them.
 *
 * The check is made from the point of view of the Swiss company of the relationship: the participant when it is Swiss, otherwise the group holding when
 * that is Swiss. A participant with a positive intercompany balance lends to the pool (the lending rate applies), a negative one borrows (the borrowing
 * rate applies). Without a Swiss company the Italian strategy answers "not applicable". Every breach is written to the compliance audit trail.
 */
final readonly class SafeHarbourService
{
    public function __construct(
        private TenantProfile $profile,
        private ComplianceStrategyResolver $strategies,
    ) {}

    public function rateFor(int $year, string $currency, SafeHarbourDirection $direction, FinancingCategory $category = FinancingCategory::Operational): ?EstvSafeHarbourRate
    {
        return EstvSafeHarbourRate::query()
            ->where('fiscal_year', $year)->where('currency', strtoupper($currency))->where('direction', $direction->value)->where('category', $category->value)
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')
            ->first();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, EstvSafeHarbourRate>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = EstvSafeHarbourRate::query()->orderByDesc('fiscal_year')->orderBy('currency')->orderBy('direction')->orderBy('category');

        if (! empty($filters['fiscal_year'])) {
            $query->where('fiscal_year', (int) $filters['fiscal_year']);
        }

        if (! empty($filters['currency'])) {
            $query->where('currency', strtoupper((string) $filters['currency']));
        }

        return $query->paginate($perPage);
    }

    /**
     * Stores (or replaces) the rate of the company for a year, currency, direction and category.
     *
     * @param  array{fiscal_year: int, currency: string, direction: string, category?: string|null, min_lending_rate?: string|float|int|null, max_borrowing_rate?: string|float|int|null, circular_reference?: string|null, notes?: string|null}  $data
     */
    public function store(array $data, ?string $actorId): EstvSafeHarbourRate
    {
        $key = [
            'tenant_id' => $this->profile->tenantId(),
            'fiscal_year' => (int) $data['fiscal_year'],
            'currency' => strtoupper($data['currency']),
            'direction' => $data['direction'],
            'category' => $data['category'] ?? FinancingCategory::Operational->value,
        ];
        $attributes = [
            'min_lending_rate' => isset($data['min_lending_rate']) ? Dec::round((string) $data['min_lending_rate'], 4) : null,
            'max_borrowing_rate' => isset($data['max_borrowing_rate']) ? Dec::round((string) $data['max_borrowing_rate'], 4) : null,
            'circular_reference' => $data['circular_reference'] ?? null,
            'notes' => $data['notes'] ?? null,
        ];

        $existing = EstvSafeHarbourRate::query()->withoutGlobalScopes()->where($key)->whereNull('deleted_at')->first();

        if ($existing !== null) {
            $existing->forceFill($attributes)->save();

            return $existing;
        }

        return EstvSafeHarbourRate::query()->create($key + $attributes + ['created_by' => $actorId]);
    }

    /**
     * Validates the rate of one pool leg. Returns null when the participant has no intercompany balance (nothing is lent or borrowed).
     *
     * @return array{verdict: SafeHarbourVerdict, direction: SafeHarbourDirection|null, swiss_party: string}|null
     */
    public function checkLeg(GroupCashPoolStructure $pool, GroupCashPoolParticipant $participant, string $intercompanyBalance, string $yearFraction, \DateTimeInterface $date): ?array
    {
        if (Dec::isZero($intercompanyBalance)) {
            return null;
        }

        $participantLends = Dec::isPositive($intercompanyBalance);
        $applied = RateRuleCalculator::effective($participantLends ? $pool->intercompany_lending_rate_rule : $pool->intercompany_borrowing_rate_rule);
        $holdingJurisdiction = $this->companyJurisdiction((string) $pool->group_holding_company_id);
        $participantJurisdiction = strtoupper((string) $participant->jurisdiction);
        $year = (int) $date->format('Y');

        if ($participantJurisdiction === Jurisdiction::Ch->value) {
            $swissParty = 'participant';
            $direction = $participantLends ? SafeHarbourDirection::AdvanceToRelated : SafeHarbourDirection::LoanFromRelated;
        } elseif ($holdingJurisdiction === Jurisdiction::Ch->value) {
            $swissParty = 'holding';
            $direction = $participantLends ? SafeHarbourDirection::LoanFromRelated : SafeHarbourDirection::AdvanceToRelated;
        } else {
            $strategy = $this->strategies->forJurisdiction($this->strategies->supports($holdingJurisdiction) ? $holdingJurisdiction : Jurisdiction::It->value);
            $verdict = $strategy->validateIntercompanyRate(new RateCheckInput($applied, SafeHarbourDirection::LoanFromRelated, (string) $pool->currency, $year, Dec::abs($intercompanyBalance), $yearFraction, null, null, null));

            return ['verdict' => $verdict, 'direction' => null, 'swiss_party' => 'none'];
        }

        $rate = $this->rateFor($year, (string) $pool->currency, $direction);
        $verdict = $this->strategies->forJurisdiction(Jurisdiction::Ch->value)->validateIntercompanyRate(new RateCheckInput(
            $applied,
            $direction,
            (string) $pool->currency,
            $year,
            Dec::abs($intercompanyBalance),
            $yearFraction,
            $rate?->min_lending_rate,
            $rate?->max_borrowing_rate,
            $rate?->circular_reference,
            $rate !== null,
        ));

        return ['verdict' => $verdict, 'direction' => $direction, 'swiss_party' => $swissParty];
    }

    /**
     * Writes a breach (or a missing rate) to the audit trail.
     *
     * @param  array<string, mixed>  $detail
     */
    public function record(string $subjectType, string $subjectId, SafeHarbourVerdict $verdict, bool $blocked, array $detail, ?string $actorId): ?ComplianceFinding
    {
        if (! in_array($verdict->status, [SafeHarbourStatus::Breach, SafeHarbourStatus::MissingRate], true)) {
            return null;
        }

        return ComplianceFinding::query()->create([
            'subject_type' => $subjectType,
            'subject_id' => $subjectId,
            'rule' => 'estv_safe_harbour',
            'status' => $verdict->status->value,
            'applied_rate' => $verdict->appliedRate,
            'reference_rate' => $verdict->referenceRate,
            'delta' => $verdict->delta,
            'hidden_distribution_base' => $verdict->hiddenDistributionBase,
            'withholding_tax_amount' => $verdict->withholdingTaxAmount,
            'blocked' => $blocked,
            'detail' => $detail + $verdict->toArray(),
            'created_by' => $actorId,
        ]);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, ComplianceFinding>
     */
    public function findings(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = ComplianceFinding::query()->orderByDesc('created_at');

        foreach (['subject_type', 'subject_id', 'status'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws FxHedgingException company_not_found
     */
    public function companyJurisdiction(string $companyId): string
    {
        $country = DB::table('companies')->where('tenant_id', $this->profile->tenantId())->where('id', $companyId)->whereNull('deleted_at')->value('country');

        if ($country === null) {
            throw FxHedgingException::because('company_not_found', [], 404);
        }

        return strtoupper((string) $country);
    }
}
