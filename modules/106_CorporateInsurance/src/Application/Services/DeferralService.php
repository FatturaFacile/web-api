<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\CorporateInsurance\Domain\Enums\DeferralStatus;
use Modules\CorporateInsurance\Domain\Exceptions\InsuranceException;
use Modules\CorporateInsurance\Domain\Services\DeferralScheduleBuilder;
use Modules\CorporateInsurance\Domain\Services\Money;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\CorporateInsurance\Models\DeferralSchedule;

/**
 * Premium competence plan (risconti attivi). The cost of the term (net premium plus insurance tax or stamp duty, none of it recoverable) is split pro rata
 * temporis by calendar month; each month is posted to the ledger once, a posted month is never posted again and a plan with posted months is never rebuilt.
 */
final class DeferralService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly DeferralScheduleBuilder $builder,
        private readonly InsuranceLedgerPoster $poster,
    ) {}

    /**
     * @return Collection<int, DeferralSchedule>
     */
    public function forPolicy(string $policyId): Collection
    {
        return DeferralSchedule::query()->where('policy_id', $policyId)->orderBy('period_start')->get();
    }

    /**
     * Plan and totals by status and fiscal year.
     *
     * @return array{posted_amount: float, pending_amount: float, total_amount: float, by_fiscal_year: list<array{fiscal_year: int, posted: float, pending: float}>}
     */
    public function summary(string $policyId): array
    {
        $posted = '0.00';
        $pending = '0.00';
        $years = [];

        foreach ($this->forPolicy($policyId) as $row) {
            $year = (int) $row->fiscal_year;
            $years[$year] ??= ['fiscal_year' => $year, 'posted' => '0.00', 'pending' => '0.00'];

            if ($row->status === DeferralStatus::Posted) {
                $posted = bcadd($posted, (string) $row->amount, 2);
                $years[$year]['posted'] = bcadd($years[$year]['posted'], (string) $row->amount, 2);
            } else {
                $pending = bcadd($pending, (string) $row->amount, 2);
                $years[$year]['pending'] = bcadd($years[$year]['pending'], (string) $row->amount, 2);
            }
        }

        ksort($years);

        return [
            'posted_amount' => (float) $posted,
            'pending_amount' => (float) $pending,
            'total_amount' => (float) bcadd($posted, $pending, 2),
            'by_fiscal_year' => array_map(static fn (array $year): array => ['fiscal_year' => $year['fiscal_year'], 'posted' => (float) $year['posted'], 'pending' => (float) $year['pending']], array_values($years)),
        ];
    }

    /**
     * Build the plan of the term. Without an explicit total the cost is the annual gross premium times the months of the term over twelve.
     *
     * @return Collection<int, DeferralSchedule>
     *
     * @throws InsuranceException schedule_exists|deferral_already_posted|premium_missing
     */
    public function generate(CorporatePolicy $policy, ?string $totalCost, bool $regenerate, bool $bookInception, ?string $userId): Collection
    {
        $existing = DeferralSchedule::query()->where('policy_id', $policy->id)->get();

        if ($existing->contains(static fn (DeferralSchedule $row): bool => $row->status === DeferralStatus::Posted)) {
            throw InsuranceException::because('deferral_already_posted');
        }

        if ($existing->isNotEmpty() && ! $regenerate) {
            throw InsuranceException::because('schedule_exists');
        }

        $total = Money::round($totalCost ?? $this->termCost($policy));

        if (! Money::isPositive($total)) {
            throw InsuranceException::because('premium_missing');
        }

        $rows = $this->builder->build(CarbonImmutable::parse($policy->effective_date), CarbonImmutable::parse($policy->expiration_date), $total);
        $tenantId = (string) $this->tenantContext->getTenantId();

        DB::transaction(function () use ($policy, $existing, $rows, $tenantId, $userId): void {
            DeferralSchedule::query()->whereIn('id', $existing->pluck('id'))->forceDelete();

            foreach ($rows as $row) {
                DeferralSchedule::query()->create($row + [
                    'company_id' => $tenantId,
                    'policy_id' => $policy->id,
                    'status' => DeferralStatus::Pending->value,
                    'created_by' => $userId,
                ]);
            }
        });

        if ($bookInception && $policy->inception_journal_entry_id === null) {
            $entry = $this->poster->postInception($policy, $total, $userId);
            $policy->update(['inception_journal_entry_id' => (string) $entry->id]);
        }

        return $this->forPolicy((string) $policy->id);
    }

    /**
     * Post the pending months up to the date, one journal entry per month. Each month is locked and re-read inside its own transaction, so two runs at
     * once (a double click, the closing batch next to the monthly one) post a month once.
     *
     * @return array{posted: int, skipped: int, amount: string, entries: list<array{schedule_id: string, journal_entry_id: string, amount: string}>}
     */
    public function post(?string $policyId, CarbonImmutable $asOf, ?int $fiscalYear, ?string $userId): array
    {
        $ids = DeferralSchedule::query()
            ->where('status', DeferralStatus::Pending->value)
            ->whereDate('period_end', '<=', $asOf->toDateString())
            ->when($policyId !== null, static fn ($query) => $query->where('policy_id', $policyId))
            ->when($fiscalYear !== null, static fn ($query) => $query->where('fiscal_year', $fiscalYear))
            ->orderBy('period_start')
            ->pluck('id');

        $posted = 0;
        $skipped = 0;
        $amount = '0.00';
        $entries = [];

        foreach ($ids as $id) {
            $result = DB::transaction(function () use ($id, $userId): ?array {
                $row = DeferralSchedule::query()->lockForUpdate()->find($id);

                if ($row === null || $row->status === DeferralStatus::Posted) {
                    return null;
                }

                $policy = CorporatePolicy::query()->findOrFail($row->policy_id);
                $entry = $this->poster->postDeferral($row, $policy, $userId);
                $row->update(['status' => DeferralStatus::Posted->value, 'journal_entry_id' => (string) $entry->id, 'posted_at' => now(), 'posted_by' => $userId, 'updated_by' => $userId]);

                return ['schedule_id' => (string) $row->id, 'journal_entry_id' => (string) $entry->id, 'amount' => (string) $row->amount];
            });

            if ($result === null) {
                $skipped++;

                continue;
            }

            $posted++;
            $amount = bcadd($amount, $result['amount'], 2);
            $entries[] = $result;
        }

        return ['posted' => $posted, 'skipped' => $skipped, 'amount' => $amount, 'entries' => $entries];
    }

    /**
     * Gross annual premium times the months of the term over twelve.
     */
    private function termCost(CorporatePolicy $policy): string
    {
        // Carbon returns fractional months: a term of 11.97 months is the twelve months of an annual policy ending the day before an anniversary.
        $months = max(1, (int) round(CarbonImmutable::parse($policy->effective_date)->diffInMonths(CarbonImmutable::parse($policy->expiration_date), true)));

        return Money::round(bcdiv(bcmul((string) $policy->gross_premium, (string) $months, 8), '12', 8));
    }
}
