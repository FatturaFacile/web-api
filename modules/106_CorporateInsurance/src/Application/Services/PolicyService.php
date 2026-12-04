<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\CorporateInsurance\Domain\Enums\PolicyStatus;
use Modules\CorporateInsurance\Domain\Exceptions\InsuranceException;
use Modules\CorporateInsurance\Domain\Services\CancellationAlertCalculator;
use Modules\CorporateInsurance\Domain\Services\PolicyTaxCalculator;
use Modules\CorporateInsurance\Models\CorporateClaim;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\CorporateInsurance\Models\DeferralSchedule;

/**
 * The policy register: create and change a policy (its fiscal terms are recomputed from the net premium), the renewal alerts on the cancellation
 * notice deadline, and the protocol numbering.
 */
final class PolicyService
{
    private const array FIELDS = [
        'policy_number', 'category', 'status', 'insurer_id', 'insurer_name', 'broker_id', 'broker_name', 'broker_email', 'broker_phone', 'effective_date',
        'expiration_date', 'tacit_renewal', 'cancellation_notice_days', 'alert_thresholds', 'provisional_premium', 'payment_frequency', 'currency',
        'fiscal_jurisdiction', 'ceiling_amount', 'sub_limits', 'deductible_fixed', 'uncovered_percentage', 'uncovered_min', 'uncovered_max', 'is_adjustable',
        'adjustment_basis', 'adjustment_rate_per_mille', 'adjustment_rate_overrides', 'minimum_guaranteed_premium', 'notes',
    ];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly PolicyTaxCalculator $taxes,
        private readonly CancellationAlertCalculator $alerts,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  status, category, fiscal_jurisdiction, q, expiring_within_days
     * @return LengthAwarePaginator<int, CorporatePolicy>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = CorporatePolicy::query()->withCount('assets');

        foreach (['status', 'category', 'fiscal_jurisdiction'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['q'])) {
            $needle = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static function (Builder $inner) use ($needle): void {
                $inner->whereRaw('LOWER(policy_number) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(insurer_name) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(COALESCE(broker_name, \'\')) LIKE ?', [$needle])
                    ->orWhereRaw('LOWER(internal_protocol) LIKE ?', [$needle]);
            });
        }

        if (isset($filters['expiring_within_days']) && $filters['expiring_within_days'] !== '') {
            $query->where('status', PolicyStatus::Active->value)
                ->whereDate('expiration_date', '<=', CarbonImmutable::today()->addDays((int) $filters['expiring_within_days'])->toDateString());
        }

        return $query->orderBy('expiration_date')->orderBy('policy_number')->paginate($perPage);
    }

    /**
     * @throws InsuranceException policy_not_found
     */
    public function find(string $id): CorporatePolicy
    {
        return CorporatePolicy::query()->find($id) ?? throw InsuranceException::because('policy_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws InsuranceException policy_period_invalid
     */
    public function create(array $data, ?string $userId): CorporatePolicy
    {
        $this->assertPeriod($data);
        $tenantId = (string) $this->tenantContext->getTenantId();

        return DB::transaction(function () use ($data, $userId, $tenantId): CorporatePolicy {
            $values = Arr::only($data, self::FIELDS) + [
                'status' => PolicyStatus::Draft->value,
                'alert_thresholds' => config('corporate_insurance.alert_thresholds'),
                'cancellation_notice_days' => (int) config('corporate_insurance.default_notice_days'),
            ];

            return CorporatePolicy::query()->create($values + $this->fiscalTerms($values, $data['tax_rate'] ?? null) + [
                'company_id' => $tenantId,
                'internal_protocol' => $this->nextProtocol(),
                'created_by' => $userId,
            ]);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws InsuranceException policy_not_found|policy_closed|policy_period_invalid
     */
    public function update(string $id, array $data, ?string $userId): CorporatePolicy
    {
        $policy = $this->find($id);

        if (in_array($policy->status, [PolicyStatus::Cancelled, PolicyStatus::Expired], true) && ! isset($data['status'])) {
            throw InsuranceException::because('policy_closed');
        }

        $merged = $data + [
            'effective_date' => $policy->effective_date->toDateString(),
            'expiration_date' => $policy->expiration_date->toDateString(),
        ];
        $this->assertPeriod($merged);

        return DB::transaction(function () use ($policy, $data, $userId): CorporatePolicy {
            $values = Arr::only($data, self::FIELDS);
            $current = [
                'provisional_premium' => (string) $policy->provisional_premium,
                'fiscal_jurisdiction' => $policy->fiscal_jurisdiction->value,
                'category' => $policy->category->value,
            ];
            // An explicit rate wins; a new category or jurisdiction goes back to the preset; otherwise the rate of the policy stays.
            $rate = match (true) {
                array_key_exists('tax_rate', $data) => $data['tax_rate'],
                isset($values['category']) || isset($values['fiscal_jurisdiction']) => null,
                default => (string) $policy->tax_rate,
            };
            $terms = $this->fiscalTerms($values + $current, $rate);

            $policy->update($values + $terms + ['updated_by' => $userId]);

            return $policy->refresh();
        });
    }

    /**
     * @throws InsuranceException policy_not_found|policy_has_claims|policy_has_postings
     */
    public function delete(string $id): void
    {
        $policy = $this->find($id);

        if (CorporateClaim::query()->where('policy_id', $policy->id)->exists()) {
            throw InsuranceException::because('policy_has_claims');
        }

        if (DeferralSchedule::query()->where('policy_id', $policy->id)->where('status', 'posted')->exists() || $policy->inception_journal_entry_id !== null) {
            throw InsuranceException::because('policy_has_postings');
        }

        DB::transaction(static function () use ($policy): void {
            $policy->assets()->delete();
            $policy->deferrals()->delete();
            $policy->adjustments()->delete();
            $policy->delete();
        });
    }

    /**
     * Net, tax and gross premium of a policy; an explicit rate overrides the preset of the jurisdiction and category.
     *
     * @param  array<string, mixed>  $values
     * @return array{tax_rate: string, tax_amount: string, gross_premium: string, vat_exemption_code: string|null}
     */
    private function fiscalTerms(array $values, mixed $rate): array
    {
        $jurisdiction = (string) ($values['fiscal_jurisdiction'] ?? 'CH');
        $breakdown = $this->taxes->breakdown((string) ($values['provisional_premium'] ?? '0'), $jurisdiction, (string) ($values['category'] ?? 'OTHER'), $rate === null ? null : (string) $rate);

        return [
            'tax_rate' => $breakdown['tax_rate'],
            'tax_amount' => $breakdown['tax_amount'],
            'gross_premium' => $breakdown['gross_premium'],
            'vat_exemption_code' => config('corporate_insurance.vat_exemption.'.$jurisdiction),
        ];
    }

    /**
     * Policies that need a decision on the cancellation notice: the deadline is within the thresholds (90, 60, 30 days) or already gone.
     *
     * @return list<array<string, mixed>>
     */
    public function expiringAlerts(?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();
        $rows = [];

        foreach (CorporatePolicy::query()->where('status', PolicyStatus::Active->value)->orderBy('expiration_date')->get() as $policy) {
            $evaluation = $this->evaluate($policy, $today);

            if ($evaluation['alert_level'] === null && ! ($evaluation['lapsed'] && $evaluation['days_to_expiration'] >= 0)) {
                continue;
            }

            $rows[] = ['policy' => $policy] + $evaluation;
        }

        return $rows;
    }

    /**
     * @return array{notice_deadline: string, days_to_deadline: int, days_to_expiration: int, alert_level: int|null, lapsed: bool, tacit_renewal: bool}
     */
    public function evaluate(CorporatePolicy $policy, ?CarbonImmutable $today = null): array
    {
        /** @var list<int> $thresholds */
        $thresholds = array_map('intval', $policy->alert_thresholds ?? (array) config('corporate_insurance.alert_thresholds'));

        return $this->alerts->evaluate(
            CarbonImmutable::parse($policy->expiration_date),
            (int) $policy->cancellation_notice_days,
            $thresholds,
            (bool) $policy->tacit_renewal,
            $today ?? CarbonImmutable::today(),
        );
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertPeriod(array $data): void
    {
        if (isset($data['effective_date'], $data['expiration_date']) && CarbonImmutable::parse((string) $data['expiration_date'])->lessThanOrEqualTo(CarbonImmutable::parse((string) $data['effective_date']))) {
            throw InsuranceException::because('policy_period_invalid');
        }
    }

    /**
     * POL-YYYY-000001, numbered per company and year (soft deleted policies keep their number).
     */
    private function nextProtocol(): string
    {
        $year = now()->format('Y');
        $count = CorporatePolicy::query()->withTrashed()->where('internal_protocol', 'like', "POL-{$year}-%")->count();

        return sprintf('POL-%s-%06d', $year, $count + 1);
    }
}
