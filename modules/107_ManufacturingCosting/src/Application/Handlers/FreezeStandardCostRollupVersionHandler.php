<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Handlers;

use Enterprise\EventBus\Services\EventDispatcher;
use Illuminate\Support\Facades\DB;
use Modules\Manufacturing\Events\StandardCostChangedEvent;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Application\Commands\ArchiveStandardCostRollupVersionCommand;
use Modules\ManufacturingCosting\Application\Commands\FreezeStandardCostRollupVersionCommand;
use Modules\ManufacturingCosting\Domain\Enums\RollupStatus;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Models\StandardCostItemBreakdown;
use Modules\ManufacturingCosting\Models\StandardCostRollupVersion;

/**
 * Freezes a simulated rollup version into the active standard of its period (one frozen version per tenant and fiscal year, none overlapping another in
 * effective dates) and publishes its unit costs to the manufactured items; archives a frozen version.
 */
final readonly class FreezeStandardCostRollupVersionHandler
{
    public function __construct(private EventDispatcher $dispatcher) {}

    public function handle(FreezeStandardCostRollupVersionCommand $command): StandardCostRollupVersion
    {
        return DB::transaction(function () use ($command): StandardCostRollupVersion {
            /** @var StandardCostRollupVersion $version */
            $version = StandardCostRollupVersion::query()->whereKey($command->versionId)->lockForUpdate()->first()
                ?? throw ManufacturingCostingException::notFound('version_not_found');

            if ($version->status !== RollupStatus::Simulated) {
                throw ManufacturingCostingException::conflict('version_frozen', ['code' => $version->code]);
            }
            if ($version->items_count < 1) {
                throw ManufacturingCostingException::unprocessable('version_not_calculated', ['code' => $version->code]);
            }

            $this->assertNoActiveVersion($version);

            $version->forceFill(['status' => RollupStatus::FrozenActive, 'frozen_at' => now(), 'frozen_by' => $command->frozenBy])->save();
            $this->publish($version);

            return $version->refresh();
        });
    }

    public function archive(ArchiveStandardCostRollupVersionCommand $command): StandardCostRollupVersion
    {
        return DB::transaction(function () use ($command): StandardCostRollupVersion {
            /** @var StandardCostRollupVersion $version */
            $version = StandardCostRollupVersion::query()->whereKey($command->versionId)->lockForUpdate()->first()
                ?? throw ManufacturingCostingException::notFound('version_not_found');

            if ($version->status !== RollupStatus::FrozenActive) {
                throw ManufacturingCostingException::conflict('version_not_frozen', ['code' => $version->code]);
            }

            $version->forceFill(['status' => RollupStatus::Archived])->save();

            return $version->refresh();
        });
    }

    /**
     * Refuses a second active version in the same fiscal year or over an overlapping effective period.
     */
    private function assertNoActiveVersion(StandardCostRollupVersion $version): void
    {
        $from = $version->effective_from->toDateString();
        $to = $version->effective_to?->toDateString();

        $others = StandardCostRollupVersion::query()
            ->where('status', RollupStatus::FrozenActive->value)
            ->whereKeyNot($version->id)
            ->get();

        foreach ($others as $other) {
            $otherTo = $other->effective_to?->toDateString();
            $overlaps = $other->effective_from->toDateString() <= ($to ?? '9999-12-31') && $from <= ($otherTo ?? '9999-12-31');
            if ($other->fiscal_year === $version->fiscal_year || $overlaps) {
                throw ManufacturingCostingException::conflict('active_version_exists', ['code' => $other->code, 'fiscal_year' => $version->fiscal_year]);
            }
        }
    }

    /**
     * Publishes the frozen unit costs to the items: machine cost joins the overhead bucket of the item, the by-product and co-product credit scales the buckets down.
     */
    private function publish(StandardCostRollupVersion $version): void
    {
        /** @var StandardCostItemBreakdown $breakdown */
        foreach (StandardCostItemBreakdown::query()->where('rollup_version_id', $version->id)->get() as $breakdown) {
            $item = MfgItem::query()->find($breakdown->mfg_item_id);
            if ($item === null || (! $breakdown->is_manufactured && $item->procurementType() === 'buy')) {
                continue;
            }

            $previous = Money::round($item->standard_cost, 4);
            $total = Money::round($breakdown->total_standard_unit_cost, 4);

            // The by-product credit and the cost shifted to co-products reduce every bucket in proportion, so that the four buckets of the item stay positive
            // and add up to the net standard cost.
            $gross = Money::add(
                Money::add(Money::add($breakdown->component_material_cost, $breakdown->direct_labor_cost), Money::add($breakdown->machine_run_and_setup_cost, $breakdown->subcontracting_cost)),
                $breakdown->manufacturing_overhead_surcharge,
            );
            $factor = Money::isPositive($gross) ? Money::div($total, $gross) : '1';
            $scaled = static fn (string $amount): string => Money::round(Money::mul($amount, $factor), 4);

            $item->update([
                'standard_material_cost' => $scaled($breakdown->component_material_cost),
                'standard_labor_cost' => $scaled($breakdown->direct_labor_cost),
                'standard_overhead_cost' => $scaled(Money::add($breakdown->machine_run_and_setup_cost, $breakdown->manufacturing_overhead_surcharge)),
                'standard_subcontract_cost' => $scaled($breakdown->subcontracting_cost),
                'standard_cost' => $total,
                'standard_cost_rolled_up_at' => now(),
            ]);

            if (Money::compare($previous, $total) !== 0) {
                $this->dispatcher->publishAndDispatch(new StandardCostChangedEvent(
                    mfgItemId: (string) $item->id,
                    oldCost: Money::toFloat($previous),
                    newCost: Money::toFloat($total),
                    reason: "Standard cost rollup version {$version->code} frozen",
                    tenantId: (string) $item->tenant_id,
                ));
            }
        }
    }
}
