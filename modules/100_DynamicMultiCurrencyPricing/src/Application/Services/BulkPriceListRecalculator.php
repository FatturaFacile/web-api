<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\Product;
use Enterprise\AuditLedger\Services\AuditLedgerService;
use Illuminate\Support\Facades\DB;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginLineStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\ProposalStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\FxCorridorEvaluator;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;

/**
 * Guided bulk repricing of a price list on a new FX rate: the preview shows, per item, the old price, the new calculated and rounded price, the
 * change in percent, the margin before and after at today's spot cost, and whether a manual override is kept or recalculated; the apply writes the
 * new prices, moves the pegged and the corridor reference rate to the new rate, resets the breach streak, closes the proposals and audit-logs
 * the run as one entry.
 */
final class BulkPriceListRecalculator
{
    public const string UPDATE = 'UPDATE';

    public const string KEEP_OVERRIDE = 'KEEP_OVERRIDE';

    public const string RECALCULATE_OVERRIDE = 'RECALCULATE_OVERRIDE';

    public const string NO_BASE = 'NO_BASE';

    public function __construct(
        private readonly PriceListPricer $pricer,
        private readonly RoundingProfileService $profiles,
        private readonly FxSpotRateProvider $rates,
        private readonly MarginProtectionGuardService $guard,
        private readonly FxCorridorEvaluator $corridor,
        private readonly AuditLedgerService $audit,
        private readonly PriceListPublisher $publisher,
    ) {}

    /**
     * The rate the list would be repriced to when the user does not type one: the latest spot rate of its FX source.
     *
     * @throws FxPricingException
     */
    public function suggestedRate(CurrencyPriceList $list): string
    {
        $spot = $this->rates->freshSpot($list->base_currency->value, $list->target_currency->value, [$list->fx_source]);

        if ($spot === null) {
            throw FxPricingException::because('fx_rate_unavailable', ['pair' => $list->base_currency->value.'/'.$list->target_currency->value]);
        }

        return $spot->rate;
    }

    /**
     * @return array{
     *     price_list_id: string, currency_pair: string, current_fx_rate: string, new_fx_rate: string, deviation_pct: string, preserve_manual_overrides: bool,
     *     summary: array<string, int|string|null>, rows: list<array<string, mixed>>
     * }
     *
     * @throws FxPricingException
     */
    public function preview(CurrencyPriceList $list, ?string $newRate = null, bool $preserveManualOverrides = true): array
    {
        $rate = $this->rateOf($list, $newRate);
        $rows = $this->rows($list, $rate, $preserveManualOverrides);

        return [
            'price_list_id' => (string) $list->id,
            'currency_pair' => $list->base_currency->value.'/'.$list->target_currency->value,
            'current_fx_rate' => (string) $list->pegged_fx_rate,
            'new_fx_rate' => $rate,
            'deviation_pct' => $this->corridor->deviationPercent($rate, (string) $list->pegged_fx_rate),
            'preserve_manual_overrides' => $preserveManualOverrides,
            'summary' => $this->summary($rows),
            'rows' => $rows,
        ];
    }

    /**
     * @return array{price_list_id: string, new_fx_rate: string, summary: array<string, int|string|null>}
     *
     * @throws FxPricingException
     */
    public function apply(CurrencyPriceList $list, ?string $newRate, bool $preserveManualOverrides, ?string $proposalId, ?string $userId): array
    {
        $rate = $this->rateOf($list, $newRate);
        $rows = $this->rows($list, $rate, $preserveManualOverrides);
        $oldRate = (string) $list->pegged_fx_rate;

        DB::transaction(function () use ($list, $rate, $rows, $oldRate, $proposalId, $userId): void {
            // One audit entry for the run: the items are written without their own entries, a repricing touches thousands of rows.
            CurrencyPriceListItem::withoutEvents(function () use ($rows, $rate): void {
                foreach ($rows as $row) {
                    if (in_array($row['action'], [self::KEEP_OVERRIDE, self::NO_BASE], true)) {
                        if ($row['action'] === self::KEEP_OVERRIDE) {
                            CurrencyPriceListItem::query()->whereKey($row['item_id'])->update(['calculated_raw_price' => $row['new_raw_price'], 'last_synced_fx_rate' => $rate, 'last_synced_at' => now()]);
                        }

                        continue;
                    }

                    CurrencyPriceListItem::query()->whereKey($row['item_id'])->update([
                        'unit_price' => $row['new_price'],
                        'calculated_raw_price' => $row['new_raw_price'],
                        'is_manual_override' => false,
                        'last_synced_fx_rate' => $rate,
                        'last_synced_at' => now(),
                    ]);
                }
            });

            $list->update(['pegged_fx_rate' => $rate, 'last_repriced_at' => now()]);

            $rule = $list->corridorRule;
            $rule?->update(['reference_fx_rate' => $rate, 'current_breach_streak_days' => 0, 'last_breach_direction' => null]);

            FxCorridorBreachProposal::query()
                ->where('currency_price_list_id', $list->id)
                ->where('status', ProposalStatus::PENDING->value)
                ->update([
                    'status' => ProposalStatus::APPLIED->value,
                    'reviewed_by_user_id' => $userId,
                    'reviewed_at' => now(),
                ]);

            $this->audit->record(
                'FX_REPRICED',
                $list,
                ['pegged_fx_rate' => $oldRate, 'proposal_id' => $proposalId],
                ['pegged_fx_rate' => $rate, 'summary' => $this->summary($rows), 'reviewed_by' => $userId],
            );
        });

        $this->publisher->sync($list->refresh());

        return ['price_list_id' => (string) $list->id, 'new_fx_rate' => $rate, 'summary' => $this->summary($rows)];
    }

    /**
     * @throws FxPricingException
     */
    private function rateOf(CurrencyPriceList $list, ?string $newRate): string
    {
        $rate = $newRate !== null && $newRate !== '' ? Decimal::of($newRate, 6) : $this->suggestedRate($list);

        if (! Decimal::isPositive($rate)) {
            throw FxPricingException::because('fx_rate_invalid');
        }

        return $rate;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function rows(CurrencyPriceList $list, string $rate, bool $preserveManualOverrides): array
    {
        $spec = $this->profiles->specFor($list);
        $rows = [];

        CurrencyPriceListItem::query()
            ->where('currency_price_list_id', $list->id)
            ->orderBy('created_at')
            ->chunkById(500, function ($items) use ($list, $rate, $preserveManualOverrides, $spec, &$rows): void {
                $products = Product::query()->whereIn('id', $items->pluck('product_id'))->get()->keyBy('id');

                foreach ($items as $item) {
                    $product = $products->get($item->product_id);
                    $priced = $product === null ? null : $this->pricer->price($list, $product, $rate, $spec);
                    $keep = $item->is_manual_override && $preserveManualOverrides;

                    $action = match (true) {
                        $priced === null => self::NO_BASE,
                        $keep => self::KEEP_OVERRIDE,
                        $item->is_manual_override => self::RECALCULATE_OVERRIDE,
                        default => self::UPDATE,
                    };

                    $finalPrice = $action === self::UPDATE || $action === self::RECALCULATE_OVERRIDE ? $priced['price'] : (string) $item->unit_price;
                    $before = $this->marginOf($list, $product, (string) $item->unit_price);
                    $after = $this->marginOf($list, $product, $finalPrice);

                    $rows[] = [
                        'item_id' => (string) $item->id,
                        'product_id' => (string) $item->product_id,
                        'sku' => $product?->sku,
                        'product_name' => $product?->name,
                        'is_manual_override' => (bool) $item->is_manual_override,
                        'action' => $action,
                        'old_price' => Decimal::of((string) $item->unit_price, 4),
                        'new_raw_price' => $priced['raw'] ?? null,
                        'new_price' => $finalPrice,
                        'calculated_price' => $priced['price'] ?? null,
                        'delta_pct' => $this->deltaPercent((string) $item->unit_price, $finalPrice),
                        'margin_before_pct' => $before['margin'],
                        'margin_after_pct' => $after['margin'],
                        'required_min_margin_pct' => $after['required'],
                        'margin_breach_after' => $after['breached'],
                    ];
                }
            });

        return $rows;
    }

    /**
     * @return array{margin: ?string, required: ?string, breached: bool}
     */
    private function marginOf(CurrencyPriceList $list, ?Product $product, string $price): array
    {
        $line = $this->guard->evaluateLine($product, $list->target_currency->value, $price, '0', (string) $list->id);

        return ['margin' => $line->marginPercent, 'required' => $line->requiredMinMarginPercent, 'breached' => $line->status === MarginLineStatus::BREACHED];
    }

    private function deltaPercent(string $old, string $new): string
    {
        return Decimal::isPositive($old) ? Decimal::round(Decimal::mul(Decimal::div(Decimal::sub($new, $old, 8), $old, 10), '100', 8), 4) : '0.0000';
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     * @return array<string, int|string|null>
     */
    private function summary(array $rows): array
    {
        $counts = array_count_values(array_column($rows, 'action'));
        $changed = array_filter($rows, static fn (array $row): bool => in_array($row['action'], [self::UPDATE, self::RECALCULATE_OVERRIDE], true));
        $average = $changed === [] ? null : Decimal::div(array_reduce($changed, static fn (string $sum, array $row): string => Decimal::add($sum, (string) $row['delta_pct'], 4), '0'), (string) count($changed), 4);

        return [
            'total' => count($rows),
            'auto_updated' => (int) ($counts[self::UPDATE] ?? 0),
            'overrides_preserved' => (int) ($counts[self::KEEP_OVERRIDE] ?? 0),
            'overrides_recalculated' => (int) ($counts[self::RECALCULATE_OVERRIDE] ?? 0),
            'without_base' => (int) ($counts[self::NO_BASE] ?? 0),
            'margin_breaches_after' => count(array_filter($rows, static fn (array $row): bool => $row['margin_breach_after'])),
            'average_delta_pct' => $average,
        ];
    }
}
