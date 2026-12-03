<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use App\Models\Product;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\SupplierCatalog\Domain\Services\PriceCalculator;
use Modules\SupplierCatalog\Models\PriceDiffItem;
use Modules\SupplierCatalog\Models\PriceDiffReport;

/**
 * One-click margin protection: after a supplier raised its prices, the sale price of the promoted products is recalculated so the margin
 * on sales and the markup on cost (mode `margin`, the two move together) or the absolute profit per unit (mode `amount`) they had when the report was built is kept, and optionally the open draft
 * quotes that sell those products are re-priced and totalled again.
 */
final class MarginRecalculationService
{
    public const string MODE_MARGIN = 'margin';

    public const string MODE_AMOUNT = 'amount';

    /**
     * @param  list<string>|null  $itemIds  diff rows to recalculate; null = every promoted row above the threshold
     * @return array{recalculated: int, skipped: list<array{item_id: string, reason: string}>, quotes_updated: int, products: list<array{product_id: string, old_cost: float, new_cost: float, old_sale: float, new_sale: float}>}
     */
    public function recalculate(PriceDiffReport $report, ?array $itemIds, string $mode, bool $updateDraftQuotes): array
    {
        $query = PriceDiffItem::query()->where('report_id', $report->id)->where('is_promoted_product', true)->whereNotNull('promoted_product_id')->whereNull('recalculated_at');

        if ($itemIds === null) {
            $query->where('exceeds_threshold', true);
        } else {
            $query->whereIn('id', $itemIds);
        }

        $summary = ['recalculated' => 0, 'skipped' => [], 'quotes_updated' => 0, 'products' => []];
        $touchedQuotes = [];

        DB::transaction(function () use ($report, $query, $mode, $updateDraftQuotes, &$summary, &$touchedQuotes): void {
            foreach ($query->orderBy('id')->get() as $item) {
                $product = Product::query()->whereKey($item->promoted_product_id)->lockForUpdate()->first();

                if ($product === null) {
                    $summary['skipped'][] = ['item_id' => (string) $item->id, 'reason' => 'product_missing'];

                    continue;
                }

                $oldCost = (float) ($item->product_cost_price ?? $product->cost_price);
                $oldSale = (float) ($item->product_sale_price ?? $product->sale_price);
                $newCost = $item->new_net_price;
                $newSale = $mode === self::MODE_AMOUNT
                    ? PriceCalculator::salePreservingAmount($oldCost, $oldSale, $newCost)
                    : PriceCalculator::salePreservingMargin($oldCost, $oldSale, $newCost);

                if ($newSale === null) {
                    $summary['skipped'][] = ['item_id' => (string) $item->id, 'reason' => 'margin_not_computable'];

                    continue;
                }

                $product->forceFill(['cost_price' => $newCost, 'sale_price' => $newSale])->save();

                if ($updateDraftQuotes) {
                    foreach ($this->repriceDraftQuotes((string) $report->tenant_id, (string) $product->id, $newSale) as $quoteId) {
                        $touchedQuotes[$quoteId] = true;
                    }
                }

                $item->forceFill(['recalculated_at' => now()])->save();
                $summary['recalculated']++;
                $summary['products'][] = ['product_id' => (string) $product->id, 'old_cost' => $oldCost, 'new_cost' => $newCost, 'old_sale' => $oldSale, 'new_sale' => $newSale];
            }

            foreach (array_keys($touchedQuotes) as $quoteId) {
                $this->retotal($quoteId);
            }
        });

        $summary['quotes_updated'] = count($touchedQuotes);

        return $summary;
    }

    /**
     * @return list<string> ids of the quotes whose lines changed
     */
    private function repriceDraftQuotes(string $tenantId, string $productId, float $newSale): array
    {
        if (! Schema::hasTable('quote_items')) {
            return [];
        }

        $lines = DB::table('quote_items')
            ->join('quotes', 'quotes.id', '=', 'quote_items.quote_id')
            ->where('quotes.tenant_id', $tenantId)
            ->where('quotes.status', 'draft')
            ->whereNull('quotes.deleted_at')
            ->where('quote_items.product_id', $productId)
            ->get(['quote_items.id', 'quote_items.quote_id', 'quote_items.quantity', 'quote_items.discount_percentage']);

        $quotes = [];

        foreach ($lines as $line) {
            DB::table('quote_items')->where('id', $line->id)->update([
                'unit_price' => $newSale,
                'line_total' => round((float) $line->quantity * $newSale * (1 - (float) $line->discount_percentage / 100), 2),
                'updated_at' => now()->format('Y-m-d H:i:s'),
            ]);
            $quotes[(string) $line->quote_id] = true;
        }

        return array_keys($quotes);
    }

    private function retotal(string $quoteId): void
    {
        $net = 0.0;
        $tax = 0.0;

        foreach (DB::table('quote_items')->where('quote_id', $quoteId)->get(['line_total', 'tax_rate']) as $line) {
            $net += (float) $line->line_total;
            $tax += round((float) $line->line_total * (float) $line->tax_rate / 100, 2);
        }

        DB::table('quotes')->where('id', $quoteId)->update([
            'total_net' => round($net, 2),
            'total_tax' => round($tax, 2),
            'total_gross' => round($net + $tax, 2),
            'updated_at' => now()->format('Y-m-d H:i:s'),
        ]);
    }
}
