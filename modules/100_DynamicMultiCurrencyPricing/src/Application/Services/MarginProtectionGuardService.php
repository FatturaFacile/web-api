<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use App\Models\Product;
use App\Models\User;
use Carbon\CarbonInterface;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginAlertStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginDocumentType;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginLineStatus;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PegSourceType;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\Decimal;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\MarginCalculator;
use Modules\DynamicMultiCurrencyPricing\Domain\Services\PriceCalculator;
use Modules\DynamicMultiCurrencyPricing\Domain\ValueObjects\MarginLineEvaluation;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;
use Modules\DynamicMultiCurrencyPricing\Models\MarginGuardAlert;
use Modules\Invoicing\Models\SalesOrder;
use Modules\Invoicing\Models\SalesQuote;
use Modules\Quoting\Infrastructure\Models\CpqQuote;

/**
 * Real-time margin protection of quotes and sales orders. For every line the latest purchase cost of the product (standard cost when it was never
 * bought) is converted into the document currency at today's SNB / ECB spot rate and compared with the net selling price (after the line
 * discount); a margin under the applicable minimum flags the line as breached and opens a BLOCKED alert. A document with an unresolved alert
 * cannot be approved, accepted or confirmed until a manager with the `approve-margin-override` permission unlocks it with a reason.
 *
 * A line that cannot be measured (no cost, no recent rate) is reported as UNAVAILABLE and does not block: the guard never decides on a made-up
 * conversion.
 */
final class MarginProtectionGuardService
{
    /** Margin the line may lose after an approval (percentage points) before the approval no longer covers it. */
    private const string APPROVAL_TOLERANCE = '0.0100';

    public function __construct(
        private readonly PurchaseCostResolver $costs,
        private readonly FxSpotRateProvider $rates,
        private readonly MarginThresholdResolver $thresholds,
        private readonly PriceListLocator $priceLists,
        private readonly MarginCalculator $margins,
        private readonly PriceCalculator $prices,
    ) {}

    /**
     * Margin of one line, without storing anything.
     */
    public function evaluateLine(
        ?Product $product,
        string $currency,
        string $unitPrice,
        string $discountPercentage = '0',
        ?string $priceListId = null,
        ?string $lineId = null,
        ?CarbonInterface $on = null,
    ): MarginLineEvaluation {
        $currency = strtoupper($currency);
        $net = $this->prices->netUnitPrice($unitPrice, $discountPercentage);
        $base = new MarginLineEvaluation(MarginLineStatus::UNAVAILABLE, $lineId, $product === null ? null : (string) $product->id, $currency, Decimal::round($net, 4));

        if ($product === null) {
            return $this->unavailable($base, 'no_product');
        }

        $priceList = $this->priceLists->forDocument($priceListId, $currency, $on);
        $item = $priceList === null ? null : CurrencyPriceListItem::query()->where('currency_price_list_id', $priceList->id)->where('product_id', $product->id)->first();
        $cost = $this->costs->resolve($product, $priceList === null ? PegSourceType::LAST_PURCHASE_COST : $priceList->peg_source_type);

        if ($cost === null) {
            return $this->unavailable($base, 'no_cost');
        }

        $rate = $this->rates->freshSpot($cost['currency'], $currency, null, $on);

        if ($rate === null) {
            return $this->unavailable($base, 'no_rate', $cost['cost'], $cost['currency']);
        }

        $converted = Decimal::round($this->prices->convert($cost['cost'], $rate->rate), 4);
        $margin = $this->margins->marginPercent($net, $converted);
        $threshold = $this->thresholds->resolve($priceList, $product, $item);
        $below = $this->margins->isBelow($margin, $threshold['percent'], $converted);

        return new MarginLineEvaluation(
            $below ? MarginLineStatus::BREACHED : MarginLineStatus::OK,
            $lineId,
            (string) $product->id,
            $currency,
            Decimal::round($net, 4),
            $cost['cost'],
            $cost['currency'],
            $rate->rate,
            $rate->effectiveDate,
            $rate->source,
            $converted,
            $margin,
            $threshold['percent'],
            $threshold['source'],
            $cost['basis'],
        );
    }

    /**
     * The stored quote or sales order of the active company with its lines.
     */
    public function documentFor(MarginDocumentType $type, string $id): object
    {
        return match ($type) {
            MarginDocumentType::QUOTE => SalesQuote::query()->with('items')->find($id) ?? $this->cpqDocument(CpqQuote::query()->with('lines')->findOrFail($id)),
            MarginDocumentType::SALES_ORDER => SalesOrder::query()->with('items')->findOrFail($id),
        };
    }

    /**
     * A CPQ proposal (module Quoting) seen as a margin document: its product lines at their unit price and line discount, in the currency of the proposal.
     */
    public function cpqDocument(CpqQuote $quote): object
    {
        $quote->loadMissing('lines');

        return (object) [
            'id' => (string) $quote->id,
            'currency' => (string) $quote->currency,
            'price_list_id' => null,
            'items' => $quote->lines->filter(static fn ($line): bool => $line->product_id !== null)->map(static fn ($line): object => (object) [
                'id' => (string) $line->id,
                'product_id' => (string) $line->product_id,
                'unit_price' => (string) $line->unit_price,
                'discount_percentage' => (string) $line->discount_percent,
            ])->values()->all(),
        ];
    }

    /**
     * Margin of every line of a document, storing the alerts: a breached line opens (or keeps) a BLOCKED alert, a line that is fine again drops it.
     * An approved alert stays approved while the margin of the line does not fall below the margin it was approved at.
     *
     * @return array{status: string, blocking_alerts: int, lines: list<array<string, mixed>>}
     */
    public function evaluateDocument(MarginDocumentType $type, object $document): array
    {
        $evaluations = $this->evaluateLines($document);

        return DB::transaction(function () use ($type, $document, $evaluations): array {
            $existing = MarginGuardAlert::query()
                ->where('document_type', $type->value)
                ->where('document_id', (string) $document->id)
                ->get()
                ->keyBy('document_line_id');

            $lines = [];
            $blocking = 0;
            $seen = [];

            foreach ($evaluations as $evaluation) {
                $alert = null;
                $seen[] = (string) $evaluation->lineId;

                if ($evaluation->isBreached()) {
                    $alert = $this->syncAlert($type, $document, $evaluation, $existing->get((string) $evaluation->lineId));
                    $blocking += $alert->status === MarginAlertStatus::APPROVED_OVERRIDE ? 0 : 1;
                } elseif ($existing->has((string) $evaluation->lineId)) {
                    $existing->get((string) $evaluation->lineId)->delete();
                }

                $lines[] = $evaluation->toArray() + ['alert_id' => $alert?->id, 'alert_status' => $alert?->status->value];
            }

            // Lines removed from the document take their alerts with them.
            $existing->reject(static fn (MarginGuardAlert $alert, string $lineId): bool => in_array($lineId, $seen, true))->each(static fn (MarginGuardAlert $alert) => $alert->delete());

            return ['status' => $blocking > 0 ? MarginLineStatus::BREACHED->value : MarginLineStatus::OK->value, 'blocking_alerts' => $blocking, 'lines' => $lines];
        });
    }

    /**
     * Refuse to approve, accept or confirm a document with a line below its minimum margin that no manager unlocked. Read only: the alerts are
     * stored by `evaluateDocument` (the screens call it as lines change), so a refusal never depends on a write the caller's transaction rolls back.
     *
     * @throws FxPricingException
     */
    public function assertDocumentAllowed(MarginDocumentType $type, object $document): void
    {
        $approved = MarginGuardAlert::query()
            ->where('document_type', $type->value)
            ->where('document_id', (string) $document->id)
            ->where('status', MarginAlertStatus::APPROVED_OVERRIDE->value)
            ->get()
            ->keyBy('document_line_id');

        $blocked = $this->evaluateLines($document)->filter(function (MarginLineEvaluation $evaluation) use ($approved): bool {
            if (! $evaluation->isBreached()) {
                return false;
            }

            // A line bought and sold in the same currency carries no exchange exposure: its margin is the business of the standard margin policies.
            if ($evaluation->purchaseCurrency !== null && strtoupper((string) $evaluation->purchaseCurrency) === strtoupper($evaluation->currency)) {
                return false;
            }

            $override = $approved->get((string) $evaluation->lineId);

            return $override === null || Decimal::cmp((string) $evaluation->marginPercent, Decimal::sub((string) $override->calculated_margin_pct, self::APPROVAL_TOLERANCE, 4), 4) < 0;
        });

        if ($blocked->isNotEmpty()) {
            /** @var MarginLineEvaluation $worst */
            $worst = $blocked->sortBy(static fn (MarginLineEvaluation $evaluation): float => (float) $evaluation->marginPercent)->first();

            throw FxPricingException::because('margin_below_minimum', [
                'lines' => $blocked->count(),
                'margin' => (string) $worst->marginPercent,
                'minimum' => (string) $worst->requiredMinMarginPercent,
                'rate' => (string) $worst->spotRate,
            ]);
        }
    }

    /**
     * A manager unlocks every blocked alert of a document with a mandatory reason; the alerts are re-evaluated first so the approval covers the
     * margin of today.
     *
     * @return array{unlocked: int, alerts: Collection<int, MarginGuardAlert>}
     *
     * @throws FxPricingException
     */
    public function unlockDocument(MarginDocumentType $type, object $document, User $manager, string $reason): array
    {
        $reason = $this->validReason($reason);
        $this->evaluateDocument($type, $document);

        $alerts = MarginGuardAlert::query()
            ->where('document_type', $type->value)
            ->where('document_id', (string) $document->id)
            ->whereIn('status', [MarginAlertStatus::BLOCKED->value, MarginAlertStatus::REJECTED->value])
            ->get();

        DB::transaction(function () use ($alerts, $manager, $reason): void {
            foreach ($alerts as $alert) {
                $alert->update([
                    'status' => MarginAlertStatus::APPROVED_OVERRIDE->value,
                    'resolved_by_user_id' => (string) $manager->getKey(),
                    'resolved_at' => now(),
                    'override_reason' => $reason,
                ]);
            }
        });

        return ['unlocked' => $alerts->count(), 'alerts' => $alerts->fresh()];
    }

    /**
     * A manager approves one alert with a reason.
     *
     * @throws FxPricingException
     */
    public function unlock(MarginGuardAlert $alert, User $manager, string $reason): MarginGuardAlert
    {
        $alert->update([
            'status' => MarginAlertStatus::APPROVED_OVERRIDE->value,
            'resolved_by_user_id' => (string) $manager->getKey(),
            'resolved_at' => now(),
            'override_reason' => $this->validReason($reason),
        ]);

        return $alert->refresh();
    }

    /**
     * A manager rejects the line: the document stays blocked until the price or the cost changes.
     *
     * @throws FxPricingException
     */
    public function reject(MarginGuardAlert $alert, User $manager, string $reason): MarginGuardAlert
    {
        $alert->update([
            'status' => MarginAlertStatus::REJECTED->value,
            'resolved_by_user_id' => (string) $manager->getKey(),
            'resolved_at' => now(),
            'override_reason' => $this->validReason($reason),
        ]);

        return $alert->refresh();
    }

    /**
     * @return Collection<int, MarginLineEvaluation>
     */
    private function evaluateLines(object $document): Collection
    {
        $items = collect($document->items ?? []);
        $products = Product::query()->whereIn('id', $items->pluck('product_id')->filter()->unique()->all())->get()->keyBy('id');
        $currency = (string) ($document->currency ?? '');

        return $items->map(fn (object $item): MarginLineEvaluation => $this->evaluateLine(
            $item->product_id === null ? null : $products->get($item->product_id),
            $currency,
            (string) $item->unit_price,
            (string) ($item->discount_percentage ?? '0'),
            isset($document->price_list_id) ? (string) $document->price_list_id : null,
            (string) $item->id,
        ))->values();
    }

    private function syncAlert(MarginDocumentType $type, object $document, MarginLineEvaluation $evaluation, ?MarginGuardAlert $existing): MarginGuardAlert
    {
        // A manager's approval keeps covering the line while its margin does not fall below the margin it was approved at.
        if ($existing !== null && $existing->status === MarginAlertStatus::APPROVED_OVERRIDE
            && Decimal::cmp((string) $evaluation->marginPercent, Decimal::sub((string) $existing->calculated_margin_pct, self::APPROVAL_TOLERANCE, 4), 4) >= 0) {
            return $existing;
        }

        // A rejection stands while the line stays below the minimum, whatever the numbers do.
        $status = $existing !== null && $existing->status === MarginAlertStatus::REJECTED ? MarginAlertStatus::REJECTED : MarginAlertStatus::BLOCKED;

        $values = [
            'product_id' => $evaluation->productId,
            'currency_code' => $evaluation->currency,
            'selling_unit_price' => (string) $evaluation->netSellingPrice,
            'purchase_cost_original' => (string) $evaluation->purchaseCostOriginal,
            'purchase_currency_code' => (string) $evaluation->purchaseCurrency,
            'spot_fx_rate_used' => (string) $evaluation->spotRate,
            'converted_purchase_cost' => (string) $evaluation->convertedCost,
            'calculated_margin_pct' => (string) ($evaluation->marginPercent ?? '0'),
            'required_min_margin_pct' => (string) $evaluation->requiredMinMarginPercent,
            'status' => $status->value,
        ];

        if ($status === MarginAlertStatus::BLOCKED) {
            $values += ['resolved_by_user_id' => null, 'resolved_at' => null, 'override_reason' => null];
        }

        if ($existing === null) {
            return MarginGuardAlert::query()->create($values + [
                'document_type' => $type->value,
                'document_id' => (string) $document->id,
                'document_line_id' => (string) $evaluation->lineId,
            ]);
        }

        $existing->update($values);

        return $existing->refresh();
    }

    private function unavailable(MarginLineEvaluation $base, string $reason, ?string $cost = null, ?string $costCurrency = null): MarginLineEvaluation
    {
        return new MarginLineEvaluation(
            MarginLineStatus::UNAVAILABLE,
            $base->lineId,
            $base->productId,
            $base->currency,
            $base->netSellingPrice,
            purchaseCostOriginal: $cost,
            purchaseCurrency: $costCurrency,
            reason: $reason,
        );
    }

    /**
     * @throws FxPricingException
     */
    private function validReason(string $reason): string
    {
        $reason = trim($reason);

        if (mb_strlen($reason) < (int) config('fx_pricing.override_reason_min_length', 10)) {
            throw FxPricingException::because('override_reason_required', ['min' => (int) config('fx_pricing.override_reason_min_length', 10)]);
        }

        return $reason;
    }
}
