<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentStatus;
use Modules\CorporateInsurance\Domain\Exceptions\InsuranceException;
use Modules\CorporateInsurance\Domain\Services\Money;
use Modules\CorporateInsurance\Domain\Services\PremiumAdjustmentCalculator;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\CorporateInsurance\Models\PremiumAdjustment;

/**
 * Year-end premium adjustment (regolazione del premio): the certified data of the year, the calculation against the policy terms and the status path
 * DRAFT, CERTIFIED, SUBMITTED, INVOICED_SETTLED. The accrual entry is posted once, from a certified adjustment.
 */
final class PremiumAdjustmentService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly CertifiedDataExtractor $extractor,
        private readonly PremiumAdjustmentCalculator $calculator,
        private readonly InsuranceLedgerPoster $poster,
        private readonly PolicyService $policies,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  policy_id, fiscal_year, status
     * @return LengthAwarePaginator<int, PremiumAdjustment>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return PremiumAdjustment::query()->with('policy:id,policy_number,insurer_name,category,currency')
            ->when(! empty($filters['policy_id']), static fn ($query) => $query->where('policy_id', (string) $filters['policy_id']))
            ->when(! empty($filters['fiscal_year']), static fn ($query) => $query->where('fiscal_year', (int) $filters['fiscal_year']))
            ->when(! empty($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->orderByDesc('fiscal_year')->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @throws InsuranceException adjustment_not_found
     */
    public function find(string $id): PremiumAdjustment
    {
        return PremiumAdjustment::query()->with('policy')->find($id) ?? throw InsuranceException::because('adjustment_not_found', [], 404);
    }

    /**
     * Step 2 of the wizard: the extraction and the calculation it gives, nothing stored.
     *
     * @param  array<string, string>  $overrides
     * @return array<string, mixed>
     */
    public function preview(string $policyId, int $fiscalYear, array $overrides = [], ?string $provisionalPaid = null): array
    {
        $policy = $this->adjustablePolicy($policyId);
        $extraction = $this->extractor->extract($policy, $fiscalYear);

        return ['policy_id' => (string) $policy->id, 'extraction' => $extraction, 'calculation' => $this->calculate($policy, $extraction, $overrides, $provisionalPaid)];
    }

    /**
     * @param  array<string, mixed>  $data  policy_id, fiscal_year, manual_overrides, override_notes, provisional_premium_paid
     *
     * @throws InsuranceException adjustment_exists|policy_not_adjustable|override_notes_required
     */
    public function create(array $data, ?string $userId): PremiumAdjustment
    {
        $policy = $this->adjustablePolicy((string) $data['policy_id']);
        $year = (int) $data['fiscal_year'];

        if (PremiumAdjustment::query()->where('policy_id', $policy->id)->where('fiscal_year', $year)->exists()) {
            throw InsuranceException::because('adjustment_exists', ['year' => $year]);
        }

        $overrides = $this->cleanOverrides($data['manual_overrides'] ?? []);
        $this->assertNotes($overrides, $data['override_notes'] ?? null);
        $extraction = $this->extractor->extract($policy, $year);
        $calculation = $this->calculate($policy, $extraction, $overrides, isset($data['provisional_premium_paid']) ? (string) $data['provisional_premium_paid'] : null);

        return PremiumAdjustment::query()->create($this->values($calculation) + [
            'company_id' => (string) $this->tenantContext->getTenantId(),
            'policy_id' => $policy->id,
            'fiscal_year' => $year,
            'status' => AdjustmentStatus::Draft->value,
            'extracted_data' => $extraction,
            'manual_overrides' => $overrides === [] ? null : $overrides,
            'override_notes' => $data['override_notes'] ?? null,
            'currency' => $policy->currency,
            'extracted_at' => now(),
            'created_by' => $userId,
        ]);
    }

    /**
     * Change the overrides and notes of a draft; `re_extract` reads the certified data again.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws InsuranceException adjustment_not_draft|override_notes_required
     */
    public function update(string $id, array $data, ?string $userId): PremiumAdjustment
    {
        $adjustment = $this->find($id);
        $this->assertStatus($adjustment, [AdjustmentStatus::Draft], 'adjustment_not_draft');

        $policy = $this->adjustablePolicy((string) $adjustment->policy_id);
        $overrides = array_key_exists('manual_overrides', $data) ? $this->cleanOverrides($data['manual_overrides'] ?? []) : ($adjustment->manual_overrides ?? []);
        $notes = array_key_exists('override_notes', $data) ? $data['override_notes'] : $adjustment->override_notes;
        $this->assertNotes($overrides, $notes);

        $extraction = ! empty($data['re_extract']) ? $this->extractor->extract($policy, (int) $adjustment->fiscal_year) : ($adjustment->extracted_data ?? $this->extractor->extract($policy, (int) $adjustment->fiscal_year));
        $provisional = isset($data['provisional_premium_paid']) ? (string) $data['provisional_premium_paid'] : (string) $adjustment->provisional_premium_paid;
        $calculation = $this->calculate($policy, $extraction, $overrides, $provisional);

        $adjustment->update($this->values($calculation) + [
            'extracted_data' => $extraction,
            'manual_overrides' => $overrides === [] ? null : $overrides,
            'override_notes' => $notes,
            'extracted_at' => ! empty($data['re_extract']) ? now() : $adjustment->extracted_at,
            'updated_by' => $userId,
        ]);

        return $adjustment->refresh();
    }

    /**
     * @throws InsuranceException adjustment_not_draft
     */
    public function certify(string $id, ?string $userId): PremiumAdjustment
    {
        $adjustment = $this->find($id);
        $this->assertStatus($adjustment, [AdjustmentStatus::Draft], 'adjustment_not_draft');
        $adjustment->update(['status' => AdjustmentStatus::Certified->value, 'certified_at' => now(), 'certified_by' => $userId, 'updated_by' => $userId]);

        return $adjustment->refresh();
    }

    /**
     * @throws InsuranceException adjustment_not_certified
     */
    public function submit(string $id, ?string $userId): PremiumAdjustment
    {
        $adjustment = $this->find($id);
        $this->assertStatus($adjustment, [AdjustmentStatus::Certified], 'adjustment_not_certified');
        $adjustment->update(['status' => AdjustmentStatus::Submitted->value, 'submitted_at' => now(), 'updated_by' => $userId]);

        return $adjustment->refresh();
    }

    /**
     * The insurer invoiced (or credited) the adjustment and it is settled.
     *
     * @throws InsuranceException adjustment_not_submitted
     */
    public function settle(string $id, ?string $reference, ?string $userId): PremiumAdjustment
    {
        $adjustment = $this->find($id);
        $this->assertStatus($adjustment, [AdjustmentStatus::Submitted], 'adjustment_not_submitted');
        $adjustment->update(['status' => AdjustmentStatus::InvoicedSettled->value, 'settled_at' => now(), 'settlement_reference' => $reference, 'updated_by' => $userId]);

        return $adjustment->refresh();
    }

    /**
     * Book the adjustment at the date (the last day of the fiscal year by default): invoice to receive when the premium goes up, credit note to
     * receive when it goes down. Done once.
     *
     * @throws InsuranceException adjustment_not_certified|accrual_already_posted|adjustment_without_delta
     */
    public function postAccrual(string $id, ?string $postingDate, ?string $userId): PremiumAdjustment
    {
        return DB::transaction(function () use ($id, $postingDate, $userId): PremiumAdjustment {
            $adjustment = PremiumAdjustment::query()->lockForUpdate()->find($id) ?? throw InsuranceException::because('adjustment_not_found', [], 404);

            if ($adjustment->accrual_journal_entry_id !== null) {
                throw InsuranceException::because('accrual_already_posted');
            }

            $this->assertStatus($adjustment, [AdjustmentStatus::Certified, AdjustmentStatus::Submitted, AdjustmentStatus::InvoicedSettled], 'adjustment_not_certified');

            $policy = $this->policies->find((string) $adjustment->policy_id);
            $date = $postingDate ?? CarbonImmutable::create((int) $adjustment->fiscal_year, 12, 31)->toDateString();
            $entry = $this->poster->postAdjustmentAccrual($adjustment, $policy, $date, $userId);

            $adjustment->update(['accrual_journal_entry_id' => (string) $entry->id, 'accrual_posting_date' => $date, 'accrual_posted_at' => now(), 'updated_by' => $userId]);

            return $adjustment->refresh();
        });
    }

    /**
     * @throws InsuranceException adjustment_not_draft
     */
    public function delete(string $id): void
    {
        $adjustment = $this->find($id);
        $this->assertStatus($adjustment, [AdjustmentStatus::Draft], 'adjustment_not_draft');
        $adjustment->delete();
    }

    /**
     * @throws InsuranceException policy_not_found|policy_not_adjustable
     */
    private function adjustablePolicy(string $policyId): CorporatePolicy
    {
        $policy = $this->policies->find($policyId);

        if (! $policy->is_adjustable || $policy->adjustment_basis === null || $policy->adjustment_rate_per_mille === null) {
            throw InsuranceException::because('policy_not_adjustable');
        }

        return $policy;
    }

    /**
     * @param  array<string, mixed>  $extraction
     * @param  array<string, string>  $overrides
     * @return array<string, mixed>
     */
    private function calculate(CorporatePolicy $policy, array $extraction, array $overrides, ?string $provisionalPaid): array
    {
        $bases = $this->extractor->basesFor($policy->adjustment_basis, $extraction);

        foreach ($overrides as $key => $value) {
            if (! array_key_exists($key, $bases)) {
                throw InsuranceException::because('override_unknown_component', ['component' => $key]);
            }

            $bases[$key] = $value;
        }

        /** @var array<string, string> $rates */
        $rates = array_map('strval', $policy->adjustment_rate_overrides ?? []);

        return $this->calculator->calculate(
            $bases,
            (string) $policy->adjustment_rate_per_mille,
            $rates,
            (string) ($policy->minimum_guaranteed_premium ?? '0'),
            $provisionalPaid ?? (string) $policy->provisional_premium,
            $policy->fiscal_jurisdiction->value,
            $policy->category->value,
            (string) $policy->tax_rate,
        ) + ['provisional_premium_paid' => Money::round($provisionalPaid ?? (string) $policy->provisional_premium)];
    }

    /**
     * @param  array<string, mixed>  $calculation
     * @return array<string, mixed>
     */
    private function values(array $calculation): array
    {
        return [
            'components' => $calculation['components'],
            'declared_base' => $calculation['declared_base'],
            'computed_premium' => $calculation['computed_premium'],
            'minimum_applied' => $calculation['minimum_applied'],
            'final_premium' => $calculation['final_premium'],
            'provisional_premium_paid' => $calculation['provisional_premium_paid'],
            'adjustment_delta' => $calculation['adjustment_delta'],
            'tax_rate' => $calculation['tax_rate'],
            'tax_amount' => $calculation['tax_amount'],
            'gross_delta' => $calculation['gross_delta'],
            'direction' => $calculation['direction'],
        ];
    }

    /**
     * @return array<string, string>
     */
    private function cleanOverrides(mixed $overrides): array
    {
        $clean = [];

        foreach ((array) $overrides as $key => $value) {
            if ($value !== null && $value !== '') {
                $clean[(string) $key] = Money::round((string) $value);
            }
        }

        return $clean;
    }

    /**
     * @param  array<string, string>  $overrides
     */
    private function assertNotes(array $overrides, mixed $notes): void
    {
        if ($overrides !== [] && trim((string) $notes) === '') {
            throw InsuranceException::because('override_notes_required');
        }
    }

    /**
     * @param  list<AdjustmentStatus>  $allowed
     */
    private function assertStatus(PremiumAdjustment $adjustment, array $allowed, string $code): void
    {
        if (! in_array($adjustment->status, $allowed, true)) {
            throw InsuranceException::because($code, ['status' => $adjustment->status->value]);
        }
    }
}
