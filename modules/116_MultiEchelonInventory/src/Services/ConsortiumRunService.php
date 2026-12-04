<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Contracts\PurchaseDraftGatewayInterface;
use Modules\MultiEchelonInventory\Domain\Enums\ConsortiumAllocationMethod;
use Modules\MultiEchelonInventory\Domain\Enums\ConsortiumMemberStatus;
use Modules\MultiEchelonInventory\Domain\Enums\ConsortiumRunStatus;
use Modules\MultiEchelonInventory\Domain\Services\ConsortiumPriceBreakResolver;
use Modules\MultiEchelonInventory\Domain\Services\LargestRemainderAllocator;
use Modules\MultiEchelonInventory\Exceptions\OptimizationException;
use Modules\MultiEchelonInventory\Models\ConsortiumAllocation;
use Modules\MultiEchelonInventory\Models\ConsortiumMember;
use Modules\MultiEchelonInventory\Models\ConsortiumRun;
use Modules\MultiEchelonInventory\Models\ConsortiumRunLine;
use Modules\MultiEchelonInventory\Models\PurchasingConsortium;

/**
 * Consolidated demand runs of a consortium: sums the net requirements of the consenting members per item, applies the supplier price break to the
 * consolidated quantity, allocates the cost to the members (to the cent: the shares of every line add up to its total exactly) and, once approved,
 * turns the run into a purchase requisition draft of the coordinating company.
 */
final readonly class ConsortiumRunService
{
    private const float SharesTolerance = 0.01;

    public function __construct(
        private ConsortiumDemandCollector $collector,
        private PurchaseDraftGatewayInterface $purchases,
    ) {}

    public function generate(PurchasingConsortium $consortium, ?string $userId): ConsortiumRun
    {
        if ($consortium->status !== 'ACTIVE') {
            throw OptimizationException::refuse('consortium_closed', [], 409);
        }

        $method = ConsortiumAllocationMethod::from($consortium->allocation_method);

        /** @var array<string, float|null> $members */
        $members = ConsortiumMember::query()
            ->where('consortium_id', $consortium->id)
            ->where('status', ConsortiumMemberStatus::Accepted->value)
            ->pluck('share_pct', 'member_tenant_id')
            ->map(static fn ($share): ?float => $share === null ? null : (float) $share)
            ->all();

        if ($method === ConsortiumAllocationMethod::FixedShare) {
            $sum = array_sum(array_map(static fn (?float $share): float => $share ?? 0.0, $members));
            if (abs($sum - 100.0) > self::SharesTolerance) {
                throw OptimizationException::refuse('consortium_shares_invalid', ['total' => rtrim(rtrim(number_format($sum, 4, '.', ''), '0'), '.')]);
            }
        }

        $demand = $this->collector->collect(array_map('strval', array_keys($members)));
        if ($demand === []) {
            throw OptimizationException::refuse('consortium_no_demand');
        }

        $breaks = $consortium->priceBreaks()->get()->map(static fn ($break): array => [
            'item_sku' => $break->item_sku,
            'min_quantity' => $break->min_quantity,
            'unit_price' => $break->unit_price,
        ])->values()->all();

        return DB::transaction(function () use ($consortium, $method, $members, $demand, $breaks, $userId): ConsortiumRun {
            $run = ConsortiumRun::query()->create([
                'consortium_id' => $consortium->id,
                'run_date' => Carbon::today(),
                'status' => ConsortiumRunStatus::Draft->value,
                'allocation_method' => $method->value,
                'currency' => $consortium->currency,
                'created_by' => $userId,
            ]);

            $totals = ['quantity' => 0.0, 'base_cents' => 0, 'total_cents' => 0];
            $involved = [];

            foreach ($demand as $sku => $item) {
                $quantity = array_sum(array_column($item['members'], 'quantity'));
                $baseValue = array_sum(array_column($item['members'], 'value'));
                $baseUnit = $quantity > 0.0 ? round($baseValue / $quantity, 4) : 0.0;
                $break = ConsortiumPriceBreakResolver::resolve((string) $sku, $quantity, $breaks);
                $unitPrice = $break['unit_price'] ?? $baseUnit;
                $baseCents = (int) round($baseValue * 100);
                $totalCents = (int) round($quantity * $unitPrice * 100);

                $line = ConsortiumRunLine::query()->create([
                    'run_id' => $run->id,
                    'item_sku' => (string) $sku,
                    'item_name' => $item['name'],
                    'total_quantity' => round($quantity, 4),
                    'base_unit_price' => $baseUnit,
                    'unit_price' => $unitPrice,
                    'price_break_min_quantity' => $break['min_quantity'] ?? null,
                    'base_amount' => $baseCents / 100,
                    'total_amount' => $totalCents / 100,
                    'created_by' => $userId,
                ]);

                $weights = match ($method) {
                    ConsortiumAllocationMethod::Quantity => array_map(static fn (array $row): float => $row['quantity'], $item['members']),
                    ConsortiumAllocationMethod::Value => array_map(static fn (array $row): float => $row['value'], $item['members']),
                    ConsortiumAllocationMethod::FixedShare => array_map(static fn (?float $share): float => $share ?? 0.0, $members),
                };
                $cents = LargestRemainderAllocator::allocate($totalCents, $weights);
                $baseShares = LargestRemainderAllocator::allocate($baseCents, array_map(static fn (array $row): float => $row['value'], $item['members']));

                foreach ($cents as $memberTenantId => $amountCents) {
                    $memberTenantId = (string) $memberTenantId;
                    $demandQuantity = $item['members'][$memberTenantId]['quantity'] ?? 0.0;
                    if ($amountCents === 0 && $demandQuantity <= 0.0) {
                        continue;
                    }

                    ConsortiumAllocation::query()->create([
                        'run_id' => $run->id,
                        'run_line_id' => $line->id,
                        'member_tenant_id' => $memberTenantId,
                        'demand_quantity' => round($demandQuantity, 4),
                        'base_amount' => ($baseShares[$memberTenantId] ?? 0) / 100,
                        'amount' => $amountCents / 100,
                        'created_by' => $userId,
                    ]);
                    $involved[$memberTenantId] = true;
                }

                $totals['quantity'] += $quantity;
                $totals['base_cents'] += $baseCents;
                $totals['total_cents'] += $totalCents;
            }

            $run->forceFill([
                'items_count' => count($demand),
                'members_count' => count($involved),
                'total_quantity' => round($totals['quantity'], 4),
                'base_amount' => $totals['base_cents'] / 100,
                'total_amount' => $totals['total_cents'] / 100,
                'savings_amount' => ($totals['base_cents'] - $totals['total_cents']) / 100,
            ])->save();

            return $run->refresh();
        });
    }

    public function approve(ConsortiumRun $run, ?string $userId): ConsortiumRun
    {
        return $this->transition($run, [ConsortiumRunStatus::Draft], static function (ConsortiumRun $locked) use ($userId): void {
            $locked->forceFill([
                'status' => ConsortiumRunStatus::Approved->value,
                'approved_by' => $userId,
                'approved_at' => Carbon::now(),
            ])->save();
        });
    }

    public function cancel(ConsortiumRun $run, ?string $userId): ConsortiumRun
    {
        return $this->transition($run, [ConsortiumRunStatus::Draft, ConsortiumRunStatus::Approved], static function (ConsortiumRun $locked) use ($userId): void {
            $locked->forceFill(['status' => ConsortiumRunStatus::Cancelled->value, 'updated_by' => $userId])->save();
        });
    }

    /**
     * Turns an approved run into one purchase requisition draft of the coordinating company for the consolidated quantities.
     */
    public function order(ConsortiumRun $run, ?string $userId): ConsortiumRun
    {
        return $this->transition($run, [ConsortiumRunStatus::Approved], function (ConsortiumRun $locked) use ($userId): void {
            $consortium = PurchasingConsortium::query()->findOrFail($locked->consortium_id);

            $lines = $locked->lines()->orderBy('item_sku')->get()->map(static fn (ConsortiumRunLine $line): array => [
                'description' => trim($line->item_sku.' - '.($line->item_name ?? '')),
                'quantity' => $line->total_quantity,
                'estimated_unit_price' => $line->unit_price,
                'supplier_id' => $consortium->supplier_id,
            ])->values()->all();

            $requisition = $this->purchases->createRequisitionDraft(
                'Consortium '.$consortium->code.' '.$locked->run_date->toDateString(),
                $lines,
                $userId,
                'Mod 235 purchasing consortium '.$consortium->name,
            );

            $locked->forceFill([
                'status' => ConsortiumRunStatus::Ordered->value,
                'purchase_requisition_id' => $requisition['id'],
                'purchase_requisition_number' => $requisition['number'],
                'ordered_at' => Carbon::now(),
            ])->save();
        });
    }

    /**
     * @param  list<ConsortiumRunStatus>  $allowedFrom
     * @param  callable(ConsortiumRun): void  $apply
     */
    private function transition(ConsortiumRun $run, array $allowedFrom, callable $apply): ConsortiumRun
    {
        return DB::transaction(function () use ($run, $allowedFrom, $apply): ConsortiumRun {
            $locked = ConsortiumRun::query()->whereKey($run->id)->lockForUpdate()->firstOrFail();

            if (! in_array($locked->status, array_map(static fn (ConsortiumRunStatus $status): string => $status->value, $allowedFrom), true)) {
                throw OptimizationException::refuse('consortium_run_state_invalid', ['status' => $locked->status], 409);
            }

            $apply($locked);

            return $locked->refresh();
        });
    }
}
