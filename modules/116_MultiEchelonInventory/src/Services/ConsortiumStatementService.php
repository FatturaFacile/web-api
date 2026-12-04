<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Models\ConsortiumRun;

/**
 * Allocation statements of the consortium runs: for the coordinator one statement per member of a run, for a member company its own statements across
 * the consortia it takes part in (approved or ordered runs only; it never sees what was charged to the others).
 */
final readonly class ConsortiumStatementService
{
    public function __construct(private TenantContext $tenants) {}

    /**
     * @return list<array{member_tenant_id: string, member_name: string|null, demand_quantity: float, base_amount: float, amount: float, savings_amount: float, lines: list<array{item_sku: string, item_name: string|null, demand_quantity: float, unit_price: float, base_amount: float, amount: float}>}>
     */
    public function forRun(ConsortiumRun $run): array
    {
        $allocations = $run->allocations()->with(['line:id,item_sku,item_name,unit_price', 'memberTenant:id,name'])->get();
        $statements = [];

        foreach ($allocations->groupBy('member_tenant_id') as $memberTenantId => $rows) {
            $lines = [];
            foreach ($rows->sortBy(static fn ($row): string => (string) $row->line?->item_sku) as $row) {
                $lines[] = [
                    'item_sku' => (string) $row->line?->item_sku,
                    'item_name' => $row->line?->item_name,
                    'demand_quantity' => $row->demand_quantity,
                    'unit_price' => (float) $row->line?->unit_price,
                    'base_amount' => $row->base_amount,
                    'amount' => $row->amount,
                ];
            }

            $base = round((float) $rows->sum('base_amount'), 2);
            $amount = round((float) $rows->sum('amount'), 2);
            $statements[] = [
                'member_tenant_id' => (string) $memberTenantId,
                'member_name' => $rows->first()?->memberTenant?->name,
                'demand_quantity' => round((float) $rows->sum('demand_quantity'), 4),
                'base_amount' => $base,
                'amount' => $amount,
                'savings_amount' => round($base - $amount, 2),
                'lines' => $lines,
            ];
        }

        usort($statements, static fn (array $a, array $b): int => strcmp((string) $a['member_name'], (string) $b['member_name']));

        return $statements;
    }

    /**
     * What the current company is charged by the consortia it consented to, one entry per run.
     *
     * @return list<array{run_id: string, consortium_code: string, consortium_name: string, coordinator_name: string|null, run_date: string, status: string, currency: string, demand_quantity: float, base_amount: float, amount: float, savings_amount: float}>
     */
    public function forCurrentCompany(): array
    {
        $tenantId = $this->tenants->getTenantId();
        if ($tenantId === null) {
            return [];
        }

        $rows = DB::table('purchasing_consortium_allocations as allocation')
            ->join('purchasing_consortium_runs as run', 'run.id', '=', 'allocation.run_id')
            ->join('purchasing_consortia as consortium', 'consortium.id', '=', 'run.consortium_id')
            ->where('allocation.member_tenant_id', $tenantId)
            ->whereNull('allocation.deleted_at')
            ->whereNull('run.deleted_at')
            ->whereNull('consortium.deleted_at')
            ->whereIn('run.status', ['APPROVED', 'ORDERED'])
            ->groupBy('run.id', 'consortium.code', 'consortium.name', 'consortium.tenant_id', 'run.run_date', 'run.status', 'run.currency')
            ->orderByDesc('run.run_date')
            ->get([
                'run.id as run_id', 'consortium.code', 'consortium.name', 'consortium.tenant_id as coordinator_id', 'run.run_date', 'run.status', 'run.currency',
                DB::raw('SUM(allocation.demand_quantity) as demand_quantity'), DB::raw('SUM(allocation.base_amount) as base_amount'), DB::raw('SUM(allocation.amount) as amount'),
            ]);

        $names = Tenant::query()->whereIn('id', $rows->pluck('coordinator_id')->unique()->all())->pluck('name', 'id');

        return $rows->map(static fn (object $row): array => [
            'run_id' => (string) $row->run_id,
            'consortium_code' => (string) $row->code,
            'consortium_name' => (string) $row->name,
            'coordinator_name' => $names[$row->coordinator_id] ?? null,
            'run_date' => substr((string) $row->run_date, 0, 10),
            'status' => (string) $row->status,
            'currency' => (string) $row->currency,
            'demand_quantity' => round((float) $row->demand_quantity, 4),
            'base_amount' => round((float) $row->base_amount, 2),
            'amount' => round((float) $row->amount, 2),
            'savings_amount' => round((float) $row->base_amount - (float) $row->amount, 2),
        ])->values()->all();
    }
}
