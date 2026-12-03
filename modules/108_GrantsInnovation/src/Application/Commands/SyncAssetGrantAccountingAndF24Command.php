<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Commands;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\GrantsInnovation\Application\Services\DossierService;
use Modules\GrantsInnovation\Application\Services\F24CeilingService;
use Modules\GrantsInnovation\Domain\Enums\DossierStatus;
use Modules\GrantsInnovation\Domain\Exceptions\GrantsDomainException;
use Modules\GrantsInnovation\Domain\Services\Oic16Calculator;
use Modules\GrantsInnovation\Models\DeferredIncomeSchedule;
use Modules\GrantsInnovation\Models\F24CreditCeiling;
use Modules\GrantsInnovation\Models\Transition50Dossier;

/**
 * Aligns the accounting of a subsidised asset with its credit: the depreciation plan of the fixed asset (module asset management) drives the OIC 16
 * deferred income (the grant is released to the profit and loss account in the same proportion as the depreciation of each year) and the credit is split in
 * the annual F24 quotas, locked until interconnection, GSE ex-post and auditor certification. Rows already posted to the ledger are never changed: a plan
 * that would change them is refused.
 */
final class SyncAssetGrantAccountingAndF24Command
{
    public function __construct(
        private readonly DossierService $dossiers,
        private readonly F24CeilingService $ceilings,
        private readonly Oic16Calculator $oic16,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array{dossier: Transition50Dossier, deferred: Collection<int, DeferredIncomeSchedule>, quotas: Collection<int, F24CreditCeiling>}
     */
    public function handle(string $dossierId, ?int $firstQuotaYear = null): array
    {
        $dossier = $this->dossiers->find($dossierId);

        if ($dossier->status === DossierStatus::Closed) {
            throw GrantsDomainException::because('dossier_closed');
        }

        if ($dossier->fixed_asset_id === null) {
            throw GrantsDomainException::because('asset_required');
        }

        if ((float) $dossier->calculated_tax_credit_amount <= 0) {
            throw GrantsDomainException::because('no_credit_to_sync');
        }

        $asset = $this->asset((string) $dossier->fixed_asset_id);
        $depreciation = $this->depreciationByYear((string) $dossier->fixed_asset_id, $asset, (int) ($dossier->interconnection_date->year ?? now()->year));
        $depreciable = $asset['depreciable_base'] > 0 ? $asset['depreciable_base'] : round(array_sum($depreciation), 2);
        $rows = $this->oic16->schedule((float) $dossier->calculated_tax_credit_amount, $depreciable, $depreciation);

        // One transaction: a refused quota plan leaves the deferred income as it was.
        $quotas = DB::transaction(function () use ($dossier, $rows, $firstQuotaYear): Collection {
            $years = [];

            foreach ($rows as $row) {
                $years[] = $row['fiscal_year'];
                $schedule = DeferredIncomeSchedule::query()->where('dossier_id', $dossier->id)->where('fiscal_year', $row['fiscal_year'])->first() ?? new DeferredIncomeSchedule;

                if ($schedule->exists && $schedule->is_posted) {
                    if (abs((float) $schedule->grant_revenue_recognized_amount - $row['grant_revenue_recognized_amount']) > 0.005) {
                        throw GrantsDomainException::because('deferred_posted_changed', ['year' => $row['fiscal_year']]);
                    }

                    continue;
                }

                $schedule->forceFill($row + ['dossier_id' => $dossier->id, 'fixed_asset_id' => $dossier->fixed_asset_id])->save();
            }

            foreach (DeferredIncomeSchedule::query()->where('dossier_id', $dossier->id)->whereNotIn('fiscal_year', $years)->get() as $stale) {
                if ($stale->is_posted) {
                    throw GrantsDomainException::because('deferred_posted_changed', ['year' => $stale->fiscal_year]);
                }

                $stale->forceDelete();
            }

            return $this->ceilings->generate($dossier, $firstQuotaYear);
        });
        $this->dossiers->pillars($dossier->refresh());

        return [
            'dossier' => $this->dossiers->find($dossierId),
            'deferred' => DeferredIncomeSchedule::query()->where('dossier_id', $dossier->id)->orderBy('fiscal_year')->get(),
            'quotas' => $quotas,
        ];
    }

    /**
     * @return array{depreciable_base: float, rate_pct: float, useful_life_years: int, in_service_year: int|null}
     */
    private function asset(string $assetId): array
    {
        if (! Schema::hasTable('eam_fixed_assets')) {
            throw GrantsDomainException::because('asset_not_found', [], 404);
        }

        $asset = DB::table('eam_fixed_assets')->where('tenant_id', $this->tenantContext->getTenantId())->where('id', $assetId)->whereNull('deleted_at')->first();

        if ($asset === null) {
            throw GrantsDomainException::because('asset_not_found', [], 404);
        }

        $base = (float) $asset->depreciable_base;

        if ($base <= 0) {
            $base = max(0.0, (float) ($asset->capitalized_cost ?: $asset->acquisition_cost) - (float) $asset->salvage_value);
        }

        $date = $asset->in_service_date ?? $asset->commissioning_date ?? $asset->capitalization_date ?? null;

        return [
            'depreciable_base' => round($base, 2),
            'rate_pct' => (float) $asset->depreciation_rate_percent,
            'useful_life_years' => (int) $asset->useful_life_years,
            'in_service_year' => $date === null ? null : (int) substr((string) $date, 0, 4),
        ];
    }

    /**
     * Depreciation of the statutory ledger by fiscal year; without a calculated plan the straight-line plan of the asset (rate on the depreciable base).
     *
     * @param  array{depreciable_base: float, rate_pct: float, useful_life_years: int, in_service_year: int|null}  $asset
     * @return array<int, float>
     */
    private function depreciationByYear(string $assetId, array $asset, int $fallbackStartYear): array
    {
        $byYear = [];

        if (Schema::hasTable('eam_depreciation_schedules')) {
            $rows = DB::table('eam_depreciation_schedules')->where('tenant_id', $this->tenantContext->getTenantId())->where('asset_id', $assetId)
                ->where('ledger_type', 'statutory')->where('status', '!=', 'reversed')->whereNull('deleted_at')->get(['period_code', 'depreciation_amount']);

            foreach ($rows as $row) {
                if (preg_match('/(\d{4})/', (string) $row->period_code, $match) === 1) {
                    $byYear[(int) $match[1]] = round(($byYear[(int) $match[1]] ?? 0.0) + (float) $row->depreciation_amount, 2);
                }
            }
        }

        if ($byYear !== []) {
            return $byYear;
        }

        if ($asset['depreciable_base'] <= 0 || $asset['rate_pct'] <= 0) {
            throw GrantsDomainException::because('depreciation_plan_missing');
        }

        $year = $asset['in_service_year'] ?? $fallbackStartYear;
        $remaining = $asset['depreciable_base'];
        $annual = round($asset['depreciable_base'] * $asset['rate_pct'] / 100, 2);

        while ($remaining > 0 && count($byYear) < 50) {
            $amount = min($annual, $remaining);
            $byYear[$year++] = round($amount, 2);
            $remaining = round($remaining - $amount, 2);
        }

        return $byYear;
    }
}
