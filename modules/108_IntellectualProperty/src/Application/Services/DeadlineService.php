<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Services;

use App\Models\PassiveInvoice;
use App\Models\Tenant;
use App\Models\User;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\Notification;
use Modules\IntellectualProperty\Domain\Enums\AnnuityPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\IpStatus;
use Modules\IntellectualProperty\Domain\Enums\IpType;
use Modules\IntellectualProperty\Domain\Exceptions\IntellectualPropertyException;
use Modules\IntellectualProperty\Domain\Services\StatutoryDeadlineCalculator;
use Modules\IntellectualProperty\Models\IpAnnuitySchedule;
use Modules\IntellectualProperty\Models\IpFamily;
use Modules\IntellectualProperty\Models\IpNationalFiling;
use Modules\IntellectualProperty\Notifications\IpDeadlineNotification;

/**
 * Statutory deadlines of the filings: priority window and PCT national phase on the filing, the annuity / renewal schedule, the payment status of the
 * open rows (upcoming, due soon, grace period, lapsed), the 90 / 60 / 30 day alerts and the recording of the payments.
 */
final class DeadlineService
{
    /** Roles of the tenant membership that hear about the deadlines. */
    private const array ALERT_ROLES = ['owner', 'admin', 'accountant'];

    public function __construct(private readonly StatutoryDeadlineCalculator $calculator) {}

    /**
     * Priority deadline (12 / 6 months), PCT national phase (30 / 31 months) and, when the filing has none, the expiration date of the right.
     */
    public function applyFilingDeadlines(IpNationalFiling $filing, IpFamily $family): void
    {
        $priority = $family->earliest_priority_date !== null ? CarbonImmutable::parse($family->earliest_priority_date) : null;
        $filingDate = CarbonImmutable::parse($filing->filing_date);

        $filing->priority_deadline_12m_6m = $priority !== null ? $this->calculator->priorityDeadline($family->ip_type, $priority) : null;
        $filing->pct_national_phase_deadline_30m_31m = $priority !== null && in_array($family->ip_type, [IpType::PATENT, IpType::UTILITY_MODEL], true)
            ? $this->calculator->pctNationalPhaseDeadline($filing->jurisdiction_office, $filing->country_code, $priority)
            : null;

        if ($filing->expiration_date === null) {
            $years = match ($family->ip_type) {
                IpType::PATENT => 20,
                IpType::UTILITY_MODEL, IpType::TRADEMARK => 10,
                IpType::INDUSTRIAL_DESIGN => 25,
                default => null,
            };
            $filing->expiration_date = $years !== null ? $filingDate->addYearsNoOverflow($years) : null;
        }

        $filing->save();
    }

    /**
     * Creates the missing annuity / renewal rows and re-dates the open ones; paid and waived rows are never touched, open rows the schedule no longer
     * contains are removed. An abandoned or expired filing gets no schedule.
     */
    public function generateSchedule(IpNationalFiling $filing, IpFamily $family, ?CarbonImmutable $today = null): int
    {
        $today ??= CarbonImmutable::today();
        $existing = IpAnnuitySchedule::query()->where('ip_national_filing_id', $filing->id)->get()
            ->keyBy(static fn (IpAnnuitySchedule $row): string => $row->fee_type->value.':'.$row->annuity_year_or_cycle);

        $active = ! in_array($filing->status, [IpStatus::ABANDONED, IpStatus::LAPSED_EXPIRED], true);
        $rows = $active ? $this->calculator->schedule($family->ip_type, $filing->jurisdiction_office, CarbonImmutable::parse($filing->filing_date)) : [];
        $kept = [];
        $created = 0;

        foreach ($rows as $row) {
            $key = $row['fee_type'].':'.$row['annuity_year_or_cycle'];
            $kept[$key] = true;
            $status = $this->calculator->statusOn(CarbonImmutable::parse($row['due_date']), CarbonImmutable::parse($row['grace_period_end_date']), $today);
            $current = $existing->get($key);

            if ($current === null) {
                IpAnnuitySchedule::query()->create($row + ['ip_national_filing_id' => (string) $filing->id, 'payment_status' => $status->value]);
                $created++;

                continue;
            }

            if ($this->isClosed($current)) {
                continue;
            }

            $current->update($row + ['payment_status' => $status->value]);
        }

        foreach ($existing as $key => $row) {
            if (! isset($kept[$key]) && ! $this->isClosed($row)) {
                $row->delete();
            }
        }

        return $created;
    }

    /**
     * Annuity rows of a filing, due date ascending.
     *
     * @return Collection<int, IpAnnuitySchedule>
     */
    public function scheduleOf(string $filingId): Collection
    {
        return IpAnnuitySchedule::query()->where('ip_national_filing_id', $filingId)->orderBy('due_date')->orderBy('annuity_year_or_cycle')->get();
    }

    /**
     * @param  array<string, mixed>  $filters  status, from, to, filing_id, family_id
     * @return Collection<int, IpAnnuitySchedule>
     */
    public function ledger(array $filters): Collection
    {
        return IpAnnuitySchedule::query()
            ->with('filing:id,ip_family_id,jurisdiction_office,country_code,application_number')
            ->when($filters['status'] ?? null, static fn ($query, string $status) => $query->where('payment_status', $status))
            ->when($filters['filing_id'] ?? null, static fn ($query, string $id) => $query->where('ip_national_filing_id', $id))
            ->when($filters['family_id'] ?? null, static fn ($query, string $id) => $query->whereHas('filing', static fn ($filing) => $filing->where('ip_family_id', $id)))
            ->when($filters['from'] ?? null, static fn ($query, string $from) => $query->whereDate('due_date', '>=', $from))
            ->when($filters['to'] ?? null, static fn ($query, string $to) => $query->whereDate('due_date', '<=', $to))
            ->orderBy('due_date')
            ->limit(500)
            ->get();
    }

    /**
     * @throws IntellectualPropertyException annuity_not_found
     */
    public function find(string $id): IpAnnuitySchedule
    {
        return IpAnnuitySchedule::query()->find($id) ?? throw IntellectualPropertyException::because('annuity_not_found', [], 404);
    }

    /**
     * Records the payment of a row, optionally linked to the expense (passive) invoice of the official fee.
     *
     * @throws IntellectualPropertyException annuity_closed | expense_invoice_not_found
     */
    public function recordPayment(string $id, string $paidDate, ?string $expenseInvoiceId): IpAnnuitySchedule
    {
        $row = $this->find($id);

        if ($this->isClosed($row)) {
            throw IntellectualPropertyException::because('annuity_closed');
        }

        if ($expenseInvoiceId !== null && ! PassiveInvoice::query()->whereKey($expenseInvoiceId)->exists()) {
            throw IntellectualPropertyException::because('expense_invoice_not_found', [], 404);
        }

        $row->update(['payment_status' => AnnuityPaymentStatus::PAID->value, 'paid_date' => $paidDate, 'expense_invoice_id' => $expenseInvoiceId]);

        return $row->refresh();
    }

    /**
     * The right is knowingly not maintained.
     *
     * @throws IntellectualPropertyException annuity_closed
     */
    public function waive(string $id): IpAnnuitySchedule
    {
        $row = $this->find($id);

        if ($this->isClosed($row)) {
            throw IntellectualPropertyException::because('annuity_closed');
        }

        $row->update(['payment_status' => AnnuityPaymentStatus::WAIVED_ABANDONED->value]);

        return $row->refresh();
    }

    /**
     * Daily run of one company: refreshes the status of the open rows, lapses the filings whose grace period is over and raises the 90 / 60 / 30 day
     * alerts (one notification per row and threshold, the tightest threshold crossed only).
     *
     * @return array{refreshed: int, grace: int, lapsed: int, alerts: int}
     */
    public function runDaily(string $tenantId, ?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();
        $stats = ['refreshed' => 0, 'grace' => 0, 'lapsed' => 0, 'alerts' => 0];
        $alertDays = (array) config('intellectual_property.alert_days');
        rsort($alertDays);

        $rows = IpAnnuitySchedule::query()->with('filing')
            ->whereNotIn('payment_status', [AnnuityPaymentStatus::PAID->value, AnnuityPaymentStatus::WAIVED_ABANDONED->value, AnnuityPaymentStatus::LAPSED->value])
            ->get();

        foreach ($rows as $row) {
            $due = CarbonImmutable::parse($row->due_date);
            $status = $this->calculator->statusOn($due, CarbonImmutable::parse($row->grace_period_end_date), $today);

            if ($status !== $row->payment_status) {
                $row->payment_status = $status;
                $stats['refreshed']++;
            }

            $stats['grace'] += $status === AnnuityPaymentStatus::IN_GRACE_PERIOD ? 1 : 0;

            if ($status === AnnuityPaymentStatus::LAPSED) {
                $stats['lapsed']++;
                $row->filing?->update(['status' => IpStatus::LAPSED_EXPIRED->value]);
            }

            $stats['alerts'] += $this->raiseAlerts($tenantId, $row, $due, $today, $alertDays);
            $row->save();
        }

        return $stats;
    }

    private function isClosed(IpAnnuitySchedule $row): bool
    {
        return in_array($row->payment_status, [AnnuityPaymentStatus::PAID, AnnuityPaymentStatus::WAIVED_ABANDONED], true);
    }

    /**
     * @param  list<int>  $alertDays  descending (90, 60, 30)
     */
    private function raiseAlerts(string $tenantId, IpAnnuitySchedule $row, CarbonImmutable $due, CarbonImmutable $today, array $alertDays): int
    {
        if ($today->greaterThan($due)) {
            return 0;
        }

        $tightest = null;

        foreach ($alertDays as $days) {
            $column = 'alert_'.$days.'d_sent_at';

            if ($today->greaterThanOrEqualTo($due->subDays($days)) && $row->{$column} === null) {
                $row->{$column} = $today->toDateTimeString();
                $tightest = $days;
            }
        }

        if ($tightest === null) {
            return 0;
        }

        $users = User::query()->whereIn('id', Tenant::query()->find($tenantId)?->users()->wherePivotIn('role', self::ALERT_ROLES)->pluck('users.id')->all() ?? [])->get();

        if ($users->isNotEmpty()) {
            Notification::send($users, new IpDeadlineNotification('annuity_due', [
                'schedule_id' => (string) $row->id,
                'filing_id' => (string) $row->ip_national_filing_id,
                'application_number' => $row->filing?->application_number,
                'fee_type' => $row->fee_type->value,
                'cycle' => $row->annuity_year_or_cycle,
                'due_date' => $due->toDateString(),
                'days_before' => $tightest,
            ]));
        }

        return 1;
    }
}
