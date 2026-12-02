<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\IndustrialCostAccounting\Domain\Enums\DriverSource;
use Modules\IndustrialCostAccounting\Models\AbcActivityPool;
use Modules\IndustrialCostAccounting\Models\IndustrialCostCenter;

/**
 * Reads the actual monthly primary costs and driver volumes from the ERP: general ledger (account prefix of the cost center), MES (machine hours of
 * the linked machine center), WMS (stock movements of the period) and payroll (active employee profiles). Every adapter answers with nothing when its
 * tables are missing or empty, so the allocation always runs on the manual pools and the overrides.
 */
final class ErpDriverCollectorService
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return array{by_center: array<string, array{hours: float|null, gl_cost: float|null}>, totals: array<string, float|null>}
     */
    public function collect(int $year, int $month): array
    {
        $from = Carbon::create($year, $month, 1)->startOfDay();
        $to = $from->copy()->endOfMonth();
        $byCenter = [];

        foreach (IndustrialCostCenter::query()->where('is_active', true)->get() as $center) {
            $byCenter[$center->id] = [
                'hours' => $center->mes_machine_center_id === null ? null : $this->machineHours((string) $center->mes_machine_center_id, $from, $to),
                'gl_cost' => $center->gl_account_prefix === null || $center->gl_account_prefix === '' ? null : $this->ledgerCost((string) $center->gl_account_prefix, $from, $to),
            ];
        }

        return [
            'by_center' => $byCenter,
            'totals' => [
                DriverSource::MES_MOD061->value => $this->totalMachineHours($from, $to),
                DriverSource::WMS_MOD051->value => $this->stockMovements($from, $to),
                DriverSource::PAYROLL_MOD075->value => $this->headcount(),
            ],
        ];
    }

    /**
     * Refreshes the driver volume of the activity pools whose driver comes from an ERP module; returns the number of updated pools.
     */
    public function syncPools(int $year, int $month): int
    {
        $totals = $this->collect($year, $month)['totals'];
        $updated = 0;

        foreach (AbcActivityPool::query()->with('driver')->get() as $pool) {
            $source = $pool->driver?->source_module->value;
            $volume = $source === null ? null : ($totals[$source] ?? null);

            if ($volume === null || $volume <= 0.0) {
                continue;
            }

            $pool->total_driver_volume = (string) $volume;
            $pool->calculated_rate_per_driver_unit = (string) ($volume > 0 ? round((float) $pool->total_activity_cost / $volume, 6) : 0);
            $pool->save();
            $updated++;
        }

        return $updated;
    }

    private function tenantId(): ?string
    {
        return $this->tenantContext->getTenantId();
    }

    private function machineHours(string $machineId, Carbon $from, Carbon $to): ?float
    {
        if (! Schema::hasTable('mfg_machine_logs')) {
            return null;
        }

        $minutes = DB::table('mfg_machine_logs')
            ->where('tenant_id', $this->tenantId())
            ->where('machine_id', $machineId)
            ->whereNull('deleted_at')
            ->whereBetween('start_time', [$from, $to])
            ->sum('run_minutes');

        return $minutes > 0 ? round((float) $minutes / 60, 6) : null;
    }

    private function totalMachineHours(Carbon $from, Carbon $to): ?float
    {
        if (! Schema::hasTable('mfg_machine_logs')) {
            return null;
        }

        $minutes = DB::table('mfg_machine_logs')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->whereBetween('start_time', [$from, $to])->sum('run_minutes');

        return $minutes > 0 ? round((float) $minutes / 60, 6) : null;
    }

    private function ledgerCost(string $prefix, Carbon $from, Carbon $to): ?float
    {
        if (! Schema::hasTable('general_ledger_lines') || ! Schema::hasTable('general_ledger_entries') || ! Schema::hasTable('chart_of_accounts')) {
            return null;
        }

        $net = DB::table('general_ledger_lines as l')
            ->join('general_ledger_entries as e', 'e.id', '=', 'l.general_ledger_entry_id')
            ->join('chart_of_accounts as a', 'a.id', '=', 'l.account_id')
            ->where('e.tenant_id', $this->tenantId())
            ->whereNull('l.deleted_at')
            ->whereNull('e.deleted_at')
            ->whereBetween('e.date', [$from->toDateString(), $to->toDateString()])
            ->where(function ($query) use ($prefix): void {
                $query->where('a.account_code', 'like', $prefix.'%')->orWhere('a.code', 'like', $prefix.'%');
            })
            ->selectRaw('COALESCE(SUM(l.debit), 0) - COALESCE(SUM(l.credit), 0) as net')
            ->value('net');

        return $net !== null && (float) $net > 0 ? round((float) $net, 4) : null;
    }

    private function stockMovements(Carbon $from, Carbon $to): ?float
    {
        if (! Schema::hasTable('stock_movements')) {
            return null;
        }

        $count = DB::table('stock_movements')->where('tenant_id', $this->tenantId())->whereBetween('executed_at', [$from, $to])->count();

        return $count > 0 ? (float) $count : null;
    }

    private function headcount(): ?float
    {
        if (! Schema::hasTable('payroll_employee_profiles')) {
            return null;
        }

        $count = DB::table('payroll_employee_profiles')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->count();

        return $count > 0 ? (float) $count : null;
    }
}
