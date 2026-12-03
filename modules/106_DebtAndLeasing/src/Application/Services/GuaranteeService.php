<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use DateTimeImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\DebtAndLeasing\Domain\Enums\GuaranteeStatus;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Models\BankGuaranteeAlert;
use Modules\DebtAndLeasing\Models\BankGuaranteeCommission;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Models\GuaranteeFacilityLine;
use Modules\DebtAndLeasing\Support\Defaults;

/**
 * Register of bank guarantees: CRUD, commission schedule and forecast, release (svincolo) and escussion.
 */
final readonly class GuaranteeService
{
    public function __construct(
        private FinancialActuarialEngine $engine,
        private DebtLedgerPoster $poster,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, BankGuaranteeSurety>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return BankGuaranteeSurety::query()
            ->with(['issuer:id,company_name,first_name,last_name', 'beneficiary:id,company_name,first_name,last_name', 'facility:id,code'])
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(isset($filters['purpose']), static fn ($query) => $query->where('guarantee_purpose', (string) $filters['purpose']))
            ->when(isset($filters['facility_id']), static fn ($query) => $query->where('credit_facility_line_id', (string) $filters['facility_id']))
            ->when(isset($filters['expiring_before']), static fn ($query) => $query->whereDate('expiry_date', '<=', (string) $filters['expiring_before']))
            ->orderBy('expiry_date')
            ->paginate($perPage);
    }

    public function find(string $id): BankGuaranteeSurety
    {
        return BankGuaranteeSurety::query()->with(['issuer:id,company_name,first_name,last_name', 'beneficiary:id,company_name,first_name,last_name', 'facility:id,code'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): BankGuaranteeSurety
    {
        $data = Defaults::withoutNulls($data, ['commission_rate_percent', 'commission_billing_frequency', 'minimum_commission_amount', 'auto_renewal_flag', 'auto_renewal_notice_days']);
        $this->assertFacilityMatches($data['credit_facility_line_id'] ?? null, (string) $data['currency'], (string) $data['guaranteed_amount'], null);

        return DB::transaction(function () use ($data, $userId): BankGuaranteeSurety {
            $guarantee = BankGuaranteeSurety::query()->create($data + [
                'status' => GuaranteeStatus::ACTIVE->value,
                'created_by' => $userId,
            ]);
            $this->generateCommissions($guarantee);

            return $this->find((string) $guarantee->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): BankGuaranteeSurety
    {
        $data = Defaults::withoutNulls($data, ['commission_rate_percent', 'commission_billing_frequency', 'minimum_commission_amount', 'auto_renewal_flag', 'auto_renewal_notice_days']);
        $guarantee = BankGuaranteeSurety::query()->findOrFail($id);
        if (! $this->isOutstanding($guarantee)) {
            throw DebtLeasingException::because('guarantee_closed');
        }
        $this->assertFacilityMatches($data['credit_facility_line_id'] ?? $guarantee->credit_facility_line_id, (string) ($data['currency'] ?? $guarantee->currency), (string) ($data['guaranteed_amount'] ?? $guarantee->guaranteed_amount), (string) $guarantee->id);

        return DB::transaction(function () use ($guarantee, $data, $userId): BankGuaranteeSurety {
            $guarantee->fill($data);
            $guarantee->updated_by = $userId;
            // A renewed expiry date brings an expiring guarantee back to active.
            if ($guarantee->status === GuaranteeStatus::EXPIRING_SOON && $guarantee->expiry_date->gt(now()->addDays((int) config('debt_and_leasing.guarantees.expiring_soon_days')))) {
                $guarantee->status = GuaranteeStatus::ACTIVE;
            }
            $guarantee->save();
            $this->generateCommissions($guarantee);

            return $this->find((string) $guarantee->id);
        });
    }

    /**
     * Rebuilds the scheduled commissions (posted ones stay): one per billing period, charged in advance, the last partial period pro rata.
     *
     * @return list<BankGuaranteeCommission>
     */
    public function generateCommissions(BankGuaranteeSurety $guarantee): array
    {
        $months = match ($guarantee->commission_billing_frequency->value) {
            'monthly' => 1,
            'quarterly' => 3,
            'semi_annual' => 6,
            default => 12,
        };
        $issue = new DateTimeImmutable($guarantee->issue_date->toDateString());
        $expiry = new DateTimeImmutable($guarantee->expiry_date->toDateString());
        $cutoff = $guarantee->released_returned_at === null ? $expiry : new DateTimeImmutable($guarantee->released_returned_at->toDateString());
        $rate = (string) $guarantee->commission_rate_percent;
        $base = $this->engine->round((string) $guarantee->guaranteed_amount);
        $minimum = $this->engine->round((string) $guarantee->minimum_commission_amount);

        BankGuaranteeCommission::query()
            ->where('bank_guarantee_id', $guarantee->id)
            ->where('status', BankGuaranteeCommission::SCHEDULED)
            ->forceDelete();
        $posted = BankGuaranteeCommission::query()->where('bank_guarantee_id', $guarantee->id)->pluck('period_start_date')->map(static fn ($date): string => $date->toDateString())->all();

        $rows = [];
        for ($period = 0; ; $period++) {
            $start = $this->engine->addMonthsClamped($issue, $period * $months);
            if ($start > $cutoff || $start >= $expiry) {
                break;
            }
            $nextStart = $this->engine->addMonthsClamped($issue, ($period + 1) * $months);
            $end = $nextStart->modify('-1 day');
            $fullDays = max(1, $this->engine->calendarDays($start, $nextStart));
            $coveredEnd = $end > $expiry ? $expiry : $end;
            $coveredDays = $end > $expiry ? $this->engine->calendarDays($start, $expiry) + 1 : $fullDays;
            $share = bcdiv((string) min($coveredDays, $fullDays), (string) $fullDays, FinancialActuarialEngine::CALC_SCALE);
            $amount = $this->engine->round(bcmul(bcmul($base, bcdiv($rate, '100', FinancialActuarialEngine::CALC_SCALE), FinancialActuarialEngine::CALC_SCALE), $share, FinancialActuarialEngine::CALC_SCALE));
            if (bccomp($amount, $minimum, 2) < 0) {
                $amount = $minimum;
            }
            if (in_array($start->format('Y-m-d'), $posted, true)) {
                continue;
            }
            $rows[] = BankGuaranteeCommission::query()->create([
                'tenant_id' => $guarantee->tenant_id,
                'company_id' => $guarantee->company_id,
                'bank_guarantee_id' => $guarantee->id,
                'period_start_date' => $start->format('Y-m-d'),
                'period_end_date' => $coveredEnd->format('Y-m-d'),
                'due_date' => $start->format('Y-m-d'),
                'base_amount' => $base,
                'rate_percent' => $rate,
                'commission_amount' => $amount,
                'status' => BankGuaranteeCommission::SCHEDULED,
            ]);
        }

        return $rows;
    }

    /**
     * Commissions expected between two dates (scheduled, not yet posted) grouped by month.
     *
     * @return array{total: string, by_month: array<string, string>, items: list<array<string, string>>}
     */
    public function commissionForecast(string $from, string $to): array
    {
        $rows = BankGuaranteeCommission::query()
            ->where('status', BankGuaranteeCommission::SCHEDULED)
            ->whereDate('due_date', '>=', $from)
            ->whereDate('due_date', '<=', $to)
            ->whereHas('guarantee', static fn ($query) => $query->whereIn('status', [GuaranteeStatus::ACTIVE->value, GuaranteeStatus::EXPIRING_SOON->value, GuaranteeStatus::PENDING_RELEASE->value]))
            ->with('guarantee:id,guarantee_number,currency')
            ->orderBy('due_date')
            ->get();

        $total = '0.00';
        $byMonth = [];
        $items = [];
        foreach ($rows as $row) {
            $amount = $this->engine->round((string) $row->commission_amount);
            $month = $row->due_date->format('Y-m');
            $byMonth[$month] = bcadd($byMonth[$month] ?? '0.00', $amount, 2);
            $total = bcadd($total, $amount, 2);
            $items[] = [
                'id' => (string) $row->id,
                'guarantee_number' => (string) $row->guarantee->guarantee_number,
                'currency' => (string) $row->guarantee->currency,
                'due_date' => $row->due_date->toDateString(),
                'commission_amount' => $amount,
            ];
        }

        return ['total' => $total, 'by_month' => $byMonth, 'items' => $items];
    }

    public function postCommission(string $commissionId, ?string $postingDate, ?string $userId): BankGuaranteeCommission
    {
        return DB::transaction(function () use ($commissionId, $postingDate, $userId): BankGuaranteeCommission {
            $commission = BankGuaranteeCommission::query()->lockForUpdate()->findOrFail($commissionId);
            if ($commission->status !== BankGuaranteeCommission::SCHEDULED || $commission->journal_entry_id !== null) {
                throw DebtLeasingException::because('commission_already_posted');
            }
            $guarantee = BankGuaranteeSurety::query()->findOrFail($commission->bank_guarantee_id);
            $entry = $this->poster->postGuaranteeCommission($guarantee, $commission, $postingDate ?? $commission->due_date->toDateString(), $userId);
            $commission->journal_entry_id = (string) $entry->id;
            $commission->status = BankGuaranteeCommission::POSTED;
            $commission->updated_by = $userId;
            $commission->save();

            return $commission;
        });
    }

    /**
     * The original deed was returned (svincolo): the guarantee closes, future commissions stop, the alerts resolve.
     */
    public function release(string $id, string $returnedAt, ?string $notes, ?string $userId): BankGuaranteeSurety
    {
        $guarantee = BankGuaranteeSurety::query()->findOrFail($id);
        if (! $this->isOutstanding($guarantee)) {
            throw DebtLeasingException::because('guarantee_closed');
        }

        return DB::transaction(function () use ($guarantee, $returnedAt, $notes, $userId): BankGuaranteeSurety {
            $guarantee->released_returned_at = Carbon::parse($returnedAt);
            $guarantee->status = GuaranteeStatus::RELEASED_RETURNED;
            if ($notes !== null) {
                $guarantee->notes = $notes;
            }
            $guarantee->updated_by = $userId;
            $guarantee->save();
            $this->generateCommissions($guarantee);
            $this->resolveAlerts($guarantee);

            return $this->find((string) $guarantee->id);
        });
    }

    /**
     * The beneficiary called the guarantee (escussione).
     */
    public function markCalled(string $id, string $calledAt, ?string $calledAmount, ?string $notes, ?string $userId): BankGuaranteeSurety
    {
        $guarantee = BankGuaranteeSurety::query()->findOrFail($id);
        if (! $this->isOutstanding($guarantee)) {
            throw DebtLeasingException::because('guarantee_closed');
        }
        if ($calledAmount !== null && bccomp($calledAmount, (string) $guarantee->guaranteed_amount, 4) > 0) {
            throw DebtLeasingException::because('called_amount_exceeds_guarantee');
        }

        return DB::transaction(function () use ($guarantee, $calledAt, $calledAmount, $notes, $userId): BankGuaranteeSurety {
            $guarantee->called_at = Carbon::parse($calledAt);
            $guarantee->called_amount = $calledAmount ?? (string) $guarantee->guaranteed_amount;
            $guarantee->status = GuaranteeStatus::CALLED_ESCUSSED;
            if ($notes !== null) {
                $guarantee->notes = $notes;
            }
            $guarantee->updated_by = $userId;
            $guarantee->save();
            $this->resolveAlerts($guarantee);

            return $this->find((string) $guarantee->id);
        });
    }

    public function acknowledgeAlert(string $alertId, ?string $userId): BankGuaranteeAlert
    {
        $alert = BankGuaranteeAlert::query()->findOrFail($alertId);
        if ($alert->status === BankGuaranteeAlert::OPEN) {
            $alert->status = BankGuaranteeAlert::ACKNOWLEDGED;
            $alert->acknowledged_at = now();
            $alert->acknowledged_by = $userId;
            $alert->save();
        }

        return $alert;
    }

    /**
     * Outstanding guaranteed amount of a facility, optionally excluding one guarantee (while it is being changed).
     */
    public function facilityUsage(string $facilityId, ?string $excludingGuaranteeId = null): string
    {
        $sum = BankGuaranteeSurety::query()
            ->outstanding()
            ->where('credit_facility_line_id', $facilityId)
            ->when($excludingGuaranteeId !== null, static fn ($query) => $query->whereKeyNot($excludingGuaranteeId))
            ->sum('guaranteed_amount');

        return $this->engine->round((string) $sum);
    }

    private function isOutstanding(BankGuaranteeSurety $guarantee): bool
    {
        return in_array($guarantee->status, [GuaranteeStatus::ACTIVE, GuaranteeStatus::EXPIRING_SOON, GuaranteeStatus::PENDING_RELEASE], true);
    }

    private function resolveAlerts(BankGuaranteeSurety $guarantee): void
    {
        BankGuaranteeAlert::query()
            ->where('bank_guarantee_id', $guarantee->id)
            ->whereIn('status', [BankGuaranteeAlert::OPEN, BankGuaranteeAlert::ACKNOWLEDGED])
            ->update(['status' => BankGuaranteeAlert::RESOLVED]);
    }

    /**
     * A guarantee cannot exceed the ceiling of its facility and must share its currency.
     */
    private function assertFacilityMatches(mixed $facilityId, string $currency, string $amount, ?string $excluding): void
    {
        if ($facilityId === null) {
            return;
        }
        $facility = GuaranteeFacilityLine::query()->findOrFail((string) $facilityId);
        if ($facility->currency !== $currency) {
            throw DebtLeasingException::because('facility_currency_mismatch', ['facility' => $facility->code, 'currency' => $facility->currency]);
        }
        $used = $this->facilityUsage((string) $facility->id, $excluding);
        if (bccomp(bcadd($used, $amount, 4), (string) $facility->ceiling_amount, 4) > 0) {
            throw DebtLeasingException::because('facility_ceiling_exceeded', ['facility' => $facility->code, 'ceiling' => (string) $facility->ceiling_amount, 'used' => $used]);
        }
    }
}
