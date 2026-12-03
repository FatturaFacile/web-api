<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Enums\LotSource;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Services\UnrealizedProfitCalculator;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsAccountMapping;
use Modules\GroupConsolidation\Models\ConsExchangeRate;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * Maintenance of the smaller inputs of a perimeter: exchange rates, account mappings and the unrealized profit lots (inventory and fixed assets).
 */
final class InputMaintenanceService
{
    public function __construct(
        private readonly PerimeterGuard $guard,
        private readonly InputLoader $loader,
        private readonly UnrealizedProfitCalculator $calculator,
    ) {}

    /**
     * @return Collection<int, ConsExchangeRate>
     */
    public function rates(ConsPerimeter $perimeter): Collection
    {
        return ConsExchangeRate::query()->where('perimeter_id', $perimeter->id)->orderBy('currency')->orderBy('rate_type')->get();
    }

    /**
     * Replaces every rate of the perimeter.
     *
     * @param  list<array{node_id?: string|null, currency: string, rate_type: string, rate: string|float|int, rate_date?: string|null}>  $rates
     * @return Collection<int, ConsExchangeRate>
     */
    public function replaceRates(ConsPerimeter $perimeter, array $rates, ?string $userId): Collection
    {
        $this->guard->assertEditable($perimeter);

        $nodeIds = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->pluck('id')->map(static fn (mixed $id): string => (string) $id)->all();

        foreach ($rates as $rate) {
            if (! empty($rate['node_id']) && ! in_array((string) $rate['node_id'], $nodeIds, true)) {
                throw GroupConsolidationException::unprocessable('node_not_found');
            }
        }

        DB::transaction(function () use ($perimeter, $rates, $userId): void {
            ConsExchangeRate::query()->where('perimeter_id', $perimeter->id)->forceDelete();

            foreach ($rates as $rate) {
                ConsExchangeRate::query()->create([
                    'tenant_id' => $perimeter->tenant_id,
                    'perimeter_id' => $perimeter->id,
                    'node_id' => $rate['node_id'] ?? null,
                    'currency' => strtoupper($rate['currency']),
                    'rate_type' => $rate['rate_type'],
                    'rate' => bcadd((string) $rate['rate'], '0', 8),
                    'rate_date' => $rate['rate_date'] ?? null,
                ]);
            }

            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'rates_saved', ['count' => count($rates)], $userId);
        });

        return $this->rates($perimeter);
    }

    /**
     * @return Collection<int, ConsAccountMapping>
     */
    public function mappings(ConsPerimeter $perimeter): Collection
    {
        return ConsAccountMapping::query()->where('perimeter_id', $perimeter->id)->orderBy('source_account_code')->get();
    }

    /**
     * Replaces every mapping of the perimeter.
     *
     * @param  list<array{node_id?: string|null, source_account_code: string, group_account_code: string, ic_tag?: string|null, counterparty_node_id?: string|null}>  $mappings
     * @return Collection<int, ConsAccountMapping>
     */
    public function replaceMappings(ConsPerimeter $perimeter, array $mappings, ?string $userId): Collection
    {
        $this->guard->assertEditable($perimeter);

        $nodeIds = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->pluck('id')->map(static fn (mixed $id): string => (string) $id)->all();

        foreach ($mappings as $mapping) {
            foreach (['node_id', 'counterparty_node_id'] as $field) {
                if (! empty($mapping[$field]) && ! in_array((string) $mapping[$field], $nodeIds, true)) {
                    throw GroupConsolidationException::unprocessable('node_not_found');
                }
            }
        }

        DB::transaction(function () use ($perimeter, $mappings, $userId): void {
            ConsAccountMapping::query()->where('perimeter_id', $perimeter->id)->forceDelete();

            foreach ($mappings as $mapping) {
                ConsAccountMapping::query()->create([
                    'tenant_id' => $perimeter->tenant_id,
                    'perimeter_id' => $perimeter->id,
                    'node_id' => $mapping['node_id'] ?? null,
                    'source_account_code' => $mapping['source_account_code'],
                    'group_account_code' => $mapping['group_account_code'],
                    'ic_tag' => $mapping['ic_tag'] ?? null,
                    'counterparty_node_id' => $mapping['counterparty_node_id'] ?? null,
                ]);
            }

            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'mappings_saved', ['count' => count($mappings)], $userId);
        });

        return $this->mappings($perimeter);
    }

    /**
     * @return Collection<int, ConsInventoryProfitElimination>
     */
    public function lots(ConsPerimeter $perimeter): Collection
    {
        return ConsInventoryProfitElimination::query()->where('perimeter_id', $perimeter->id)->orderBy('created_at')->get();
    }

    public function findLot(string $lotId): ConsInventoryProfitElimination
    {
        $lot = ConsInventoryProfitElimination::query()->whereKey($lotId)->first();

        if ($lot === null) {
            throw GroupConsolidationException::notFound('lot_not_found');
        }

        return $lot;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createLot(ConsPerimeter $perimeter, array $data, ?string $userId): ConsInventoryProfitElimination
    {
        $this->guard->assertEditable($perimeter);

        return DB::transaction(function () use ($perimeter, $data, $userId): ConsInventoryProfitElimination {
            $attributes = $this->lotAttributes($perimeter, $data, null);

            $lot = ConsInventoryProfitElimination::query()->create($attributes + [
                'tenant_id' => $perimeter->tenant_id,
                'perimeter_id' => $perimeter->id,
                'source' => $data['source'] ?? LotSource::Manual->value,
            ]);

            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'lot_saved', ['lot_id' => $lot->id], $userId);

            return $lot->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateLot(string $lotId, array $data, ?string $userId): ConsInventoryProfitElimination
    {
        $lot = $this->findLot($lotId);
        $perimeter = $this->guard->find((string) $lot->perimeter_id);
        $this->guard->assertEditable($perimeter);

        return DB::transaction(function () use ($perimeter, $lot, $data, $userId): ConsInventoryProfitElimination {
            $lot->update($this->lotAttributes($perimeter, $data, $lot));
            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'lot_saved', ['lot_id' => $lot->id], $userId);

            return $lot->refresh();
        });
    }

    public function deleteLot(string $lotId, ?string $userId): void
    {
        $lot = $this->findLot($lotId);
        $perimeter = $this->guard->find((string) $lot->perimeter_id);
        $this->guard->assertEditable($perimeter);

        DB::transaction(function () use ($perimeter, $lot, $userId): void {
            $lot->forceDelete();
            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'lot_deleted', ['lot_id' => $lot->id], $userId);
        });
    }

    /**
     * Unrealized profit lots from the intragroup transactions recorded in the general ledger (Mod 021 intercompany): one lot for every transaction between
     * two internal entities of the perimeter that is not imported yet.
     *
     * @return Collection<int, ConsInventoryProfitElimination>
     */
    public function importFromIntercompany(ConsPerimeter $perimeter, ?string $userId): Collection
    {
        $this->guard->assertEditable($perimeter);

        $nodes = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->whereNotNull('company_tenant_id')->get();
        $byTenant = [];

        foreach ($nodes as $node) {
            $byTenant[(string) $node->company_tenant_id] = $node;
        }

        $created = [];

        DB::transaction(function () use ($perimeter, $byTenant, $userId, &$created): void {
            $transactions = DB::table('gl_intragroup_transactions')
                ->where('tenant_id', $perimeter->tenant_id)
                ->whereIn('seller_tenant_id', array_keys($byTenant))
                ->whereIn('buyer_tenant_id', array_keys($byTenant))
                ->whereNull('deleted_at')
                ->where('transaction_date', '<=', $perimeter->period_end->toDateString())
                ->get();

            foreach ($transactions as $transaction) {
                $reference = (string) $transaction->id;

                if (ConsInventoryProfitElimination::query()->where('perimeter_id', $perimeter->id)->where('lot_reference', $reference)->exists()) {
                    continue;
                }

                $seller = $byTenant[(string) $transaction->seller_tenant_id];
                $buyer = $byTenant[(string) $transaction->buyer_tenant_id];
                $price = Dec::norm((string) ($transaction->sale_price ?? '0'));
                $remaining = Dec::percentOf($price, (string) $transaction->remaining_percentage);
                $fixed = str_contains(strtolower((string) $transaction->asset_type), 'fixed') || str_contains(strtolower((string) $transaction->asset_type), 'asset');
                $margin = $transaction->margin_amount !== null
                    ? (string) $transaction->margin_amount
                    : ($transaction->seller_cost !== null ? Dec::sub($price, (string) $transaction->seller_cost) : '0');
                $marginPct = Dec::isZero($price) ? '0' : bcmul(bcdiv($margin, $price, 12), '100', 4);

                $lot = ConsInventoryProfitElimination::query()->create($this->computed([
                    'kind' => $fixed ? LotKind::FixedAsset->value : LotKind::Inventory->value,
                    'seller_node_id' => (string) $seller->id,
                    'buyer_node_id' => (string) $buyer->id,
                    'item_reference' => (string) $transaction->asset_type.' '.substr((string) $transaction->transaction_date, 0, 10),
                    'lot_reference' => $reference,
                    'original_quantity' => '1',
                    'remaining_quantity' => bcdiv((string) $transaction->remaining_percentage, '100', 4),
                    'unit_transfer_price' => $price,
                    'remaining_value' => $fixed ? $price : $remaining,
                    'seller_carrying_value' => $fixed && $transaction->seller_cost !== null ? (string) $transaction->seller_cost : null,
                    'seller_margin_pct' => $marginPct,
                    'useful_life_years' => $transaction->useful_life_years,
                    'years_elapsed' => $fixed ? $this->yearsSince((string) $transaction->transaction_date, $perimeter->period_end->toDateString()) : null,
                    'buyer_tax_rate_pct' => (string) $buyer->tax_rate_pct,
                ]) + ['tenant_id' => $perimeter->tenant_id, 'perimeter_id' => $perimeter->id, 'source' => LotSource::Intercompany->value]);

                $created[] = $lot;
            }

            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'lot_saved', ['count' => count($created), 'source' => 'intercompany'], $userId);
        });

        return new Collection($created);
    }

    /**
     * Previews the unrealized profit and the deferred tax of the lots of a perimeter without storing anything.
     *
     * @return array{items: list<array<string, mixed>>, totals: array<string, string>}
     */
    public function calculate(ConsPerimeter $perimeter): array
    {
        $result = $this->calculator->calculate($this->loader->lots($perimeter), $this->loader->nodes($perimeter));

        return ['items' => $result['items'], 'totals' => $result['totals']];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function lotAttributes(ConsPerimeter $perimeter, array $data, ?ConsInventoryProfitElimination $current): array
    {
        $merged = array_merge($current?->only([
            'kind', 'seller_node_id', 'buyer_node_id', 'item_reference', 'lot_reference', 'original_quantity', 'remaining_quantity', 'unit_transfer_price',
            'remaining_value', 'seller_carrying_value', 'seller_margin_pct', 'useful_life_years', 'years_elapsed', 'buyer_tax_rate_pct',
        ]) ?? [], $data);

        $nodes = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->whereIn('id', [$merged['seller_node_id'], $merged['buyer_node_id']])->get()->keyBy(fn (ConsSubsidiaryNode $node): string => (string) $node->id);

        if (! isset($nodes[(string) $merged['seller_node_id']], $nodes[(string) $merged['buyer_node_id']]) || (string) $merged['seller_node_id'] === (string) $merged['buyer_node_id']) {
            throw GroupConsolidationException::unprocessable('lot_nodes_invalid');
        }

        $kind = $merged['kind'] instanceof LotKind ? $merged['kind'] : LotKind::from((string) $merged['kind']);
        $merged['kind'] = $kind->value;

        if (! array_key_exists('buyer_tax_rate_pct', $data) && ($current === null)) {
            $merged['buyer_tax_rate_pct'] = (string) $nodes[(string) $merged['buyer_node_id']]->tax_rate_pct;
        }

        if ($kind === LotKind::Inventory && ! isset($data['remaining_value']) && ($current === null || array_key_exists('remaining_quantity', $data) || array_key_exists('unit_transfer_price', $data))) {
            $merged['remaining_value'] = Dec::mul((string) ($merged['remaining_quantity'] ?? '0'), (string) ($merged['unit_transfer_price'] ?? '0'));
        }

        if ($kind === LotKind::FixedAsset && ($merged['seller_carrying_value'] ?? null) === null && ! isset($merged['seller_margin_pct'])) {
            throw GroupConsolidationException::unprocessable('lot_margin_missing');
        }

        return $this->computed($merged);
    }

    /**
     * Fills the computed unrealized profit, depreciation adjustment and deferred tax asset of a lot (before the share of the parties).
     *
     * @param  array<string, mixed>  $lot
     * @return array<string, mixed>
     */
    private function computed(array $lot): array
    {
        $kind = $lot['kind'] instanceof LotKind ? $lot['kind'] : LotKind::from((string) $lot['kind']);
        $amounts = $this->calculator->amounts([
            'kind' => $kind,
            'remaining_value' => (string) ($lot['remaining_value'] ?? '0'),
            'seller_margin_pct' => isset($lot['seller_margin_pct']) ? (string) $lot['seller_margin_pct'] : null,
            'seller_carrying_value' => isset($lot['seller_carrying_value']) ? (string) $lot['seller_carrying_value'] : null,
            'useful_life_years' => isset($lot['useful_life_years']) ? (int) $lot['useful_life_years'] : null,
            'years_elapsed' => isset($lot['years_elapsed']) ? (string) $lot['years_elapsed'] : null,
        ]);

        $lot['kind'] = $kind->value;
        $lot['seller_margin_pct'] = $amounts['margin_pct'];
        $lot['upi_amount'] = $amounts['gain'];
        $lot['depreciation_adjustment'] = $amounts['depreciation'];
        $lot['dta_amount'] = Dec::percentOf($amounts['net'], (string) ($lot['buyer_tax_rate_pct'] ?? '0'));

        return $lot;
    }

    private function yearsSince(string $from, string $to): string
    {
        $days = (int) (new \DateTimeImmutable(substr($from, 0, 10)))->diff(new \DateTimeImmutable($to))->days;

        return number_format(max(0, $days) / 365, 2, '.', '');
    }
}
