<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\GrantsInnovation\Domain\Enums\QuotaStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Domain\Services\F24QuotaPlanner;
use Modules\GrantsInnovation\Models\F24CreditCeiling;
use Modules\GrantsInnovation\Models\Transition50Dossier;

/**
 * Annual F24 compensation quotas of the credit of a dossier. The quotas stay locked until the interconnection is verified, the GSE ex-post is submitted
 * and the auditor has certified; the compensation of the F24 module (utilize) is refused on a locked quota and never exceeds the available balance.
 */
final class F24CeilingService
{
    public function __construct(private readonly F24QuotaPlanner $planner, private readonly GrantsLedgerPoster $ledger) {}

    /**
     * @return list<array{installment_year: int, installment_number: int, amount: float}>
     */
    public function preview(float $total, int $installments, int $firstYear): array
    {
        return $this->planner->split($total, $installments, $firstYear);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Collection<int, F24CreditCeiling>
     */
    public function list(array $filters): Collection
    {
        $query = F24CreditCeiling::query()->orderBy('installment_year')->orderBy('installment_number');

        foreach (['project_id', 'dossier_id', 'status', 'tax_code'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, (string) $filters[$column]);
            }
        }

        return $query->get();
    }

    /**
     * Creates or aligns the quotas of the dossier with its credit. A quota already used can never go below what was compensated.
     *
     * @return Collection<int, F24CreditCeiling>
     */
    public function generate(Transition50Dossier $dossier, ?int $firstYear = null, ?int $installments = null): Collection
    {
        $project = $dossier->project;
        $taxCode = $project->project_type->f24TaxCode() ?? throw GrantsDomainException::because('f24_not_applicable');
        $count = $installments ?? $project->project_type->defaultInstallments();
        $year = $firstYear ?? ((int) ($dossier->interconnection_date->year ?? now()->year) + 1);
        $quotas = $this->planner->split((float) $dossier->calculated_tax_credit_amount, $count, $year);
        $unlocked = $this->unlocked($dossier);

        DB::transaction(function () use ($dossier, $quotas, $taxCode, $count, $unlocked): void {
            foreach ($quotas as $quota) {
                $row = F24CreditCeiling::query()->where('dossier_id', $dossier->id)->where('installment_number', $quota['installment_number'])->first() ?? new F24CreditCeiling;

                if ($row->exists && (float) $row->utilized_amount > $quota['amount']) {
                    throw GrantsDomainException::because('quota_below_utilized', ['number' => $quota['installment_number']]);
                }

                $row->forceFill([
                    'project_id' => $dossier->project_id, 'dossier_id' => $dossier->id, 'tax_code' => $taxCode, 'installment_year' => $quota['installment_year'],
                    'installment_number' => $quota['installment_number'], 'total_installments' => $count, 'allocated_quota_amount' => $quota['amount'],
                ]);
                $this->settle($row, $unlocked);
                $row->save();
            }

            // A shorter plan: the quotas beyond the new count go away when nothing was compensated on them.
            foreach (F24CreditCeiling::query()->where('dossier_id', $dossier->id)->where('installment_number', '>', $count)->get() as $extra) {
                if ((float) $extra->utilized_amount > 0) {
                    throw GrantsDomainException::because('quota_below_utilized', ['number' => $extra->installment_number]);
                }

                $extra->forceDelete();
            }
        });

        return F24CreditCeiling::query()->where('dossier_id', $dossier->id)->orderBy('installment_number')->get();
    }

    /**
     * Aligns the lock of every quota of the dossier with the current unlock conditions.
     */
    public function refreshUnlock(Transition50Dossier $dossier): void
    {
        $unlocked = $this->unlocked($dossier);

        foreach (F24CreditCeiling::query()->where('dossier_id', $dossier->id)->get() as $row) {
            $this->settle($row, $unlocked);
            $row->save();
        }
    }

    /**
     * Compensation in the F24 form: the quota must be unlocked, due (its year has started) and have the balance.
     *
     * @throws GrantsDomainException f24_locked, f24_quota_not_due, f24_exceeds_balance
     */
    public function utilize(string $id, float $amount): F24CreditCeiling
    {
        return DB::transaction(function () use ($id, $amount): F24CreditCeiling {
            $quota = F24CreditCeiling::query()->lockForUpdate()->find($id) ?? throw GrantsDomainException::because('quota_not_found', [], 404);

            if ($quota->dossier_id !== null) {
                $dossier = Transition50Dossier::query()->find($quota->dossier_id);
                $this->settle($quota, $dossier !== null && $this->unlocked($dossier));
            }

            if (! $quota->unlock_condition_met) {
                throw GrantsDomainException::because('f24_locked');
            }

            if ($quota->installment_year > (int) now()->year) {
                throw GrantsDomainException::because('f24_quota_not_due', ['year' => $quota->installment_year]);
            }

            if ($amount <= 0 || round($amount, 2) > round((float) $quota->available_balance, 2)) {
                throw GrantsDomainException::because('f24_exceeds_balance', ['available' => (float) $quota->available_balance]);
            }

            $quota->utilized_amount = (string) round((float) $quota->utilized_amount + $amount, 2);
            $this->settle($quota, true);
            $quota->save();
            $this->ledger->postF24Compensation($quota, $amount, request()->user()?->getKey() === null ? null : (string) request()->user()->getKey());

            return $quota->refresh();
        });
    }

    public function unlocked(Transition50Dossier $dossier): bool
    {
        return $this->planner->unlocked($dossier->interconnection_verified, $dossier->gse_ex_post_status, $dossier->auditor_certified);
    }

    private function settle(F24CreditCeiling $row, bool $unlocked): void
    {
        $allocated = (float) $row->allocated_quota_amount;
        $used = (float) $row->utilized_amount;
        $available = round($allocated - $used, 2);

        $row->forceFill([
            'utilized_amount' => $used,
            'available_balance' => $available,
            'unlock_condition_met' => $unlocked,
            'status' => match (true) {
                ! $unlocked => QuotaStatus::Locked->value,
                $available <= 0 => QuotaStatus::Exhausted->value,
                $used > 0 => QuotaStatus::PartiallyUsed->value,
                default => QuotaStatus::Available->value,
            },
        ]);
    }
}
