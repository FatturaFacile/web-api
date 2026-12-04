<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use App\Models\Contact;
use App\Models\PosTerminal;
use App\Models\PriceList;
use App\Models\PriceListItem;
use App\Models\Product;
use App\Models\ProductCategory;
use App\Models\VatCode;
use App\Models\Warehouse;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Services\ProductStockLedger;
use Modules\PosTerminal\Application\Queries\GetPosProductCatalogSnapshotQuery;
use Modules\PosTerminal\Application\Services\PosCustomerService;
use Modules\PosTerminal\Application\Services\TerminalSettings;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Http\Resources\PosTerminalResource;

/**
 * GetPosProductCatalogSnapshotQuery: one lightweight JSON document with everything the till needs to sell offline: active products with their
 * barcodes, VAT and stock of the terminal warehouse, categories, price lists with their tier rules (parent lists flattened), VAT rules of the
 * jurisdiction, the customer directory essentials, lots and serial numbers in stock.
 */
final readonly class GetPosProductCatalogSnapshotHandler
{
    private const int CUSTOMER_LIMIT = 5000;

    public function __construct(
        private ProductStockLedger $ledger,
        private PosCustomerService $customers,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetPosProductCatalogSnapshotQuery $query): array
    {
        $terminal = PosTerminal::query()->find($query->posTerminalId) ?? throw PosException::because('terminal_not_found', [], 404);
        $warehouse = Warehouse::query()->find($terminal->warehouse_id) ?? throw PosException::because('terminal_without_warehouse');
        $settings = TerminalSettings::of($terminal);

        $products = Product::query()->where('is_active', true)->orderBy('name')->get();
        $stockItems = StockItem::query()->whereIn('product_id', $products->pluck('id'))->get()->keyBy('product_id');
        $levels = $this->ledger->levels((string) $warehouse->id)->keyBy('product_id');
        $vatRules = VatCode::query()->where('is_active', true)->where('country_iso', $settings->jurisdiction->value)->get();

        return [
            'generated_at' => now()->toIso8601String(),
            'terminal' => (new PosTerminalResource($terminal))->resolve(),
            'warehouse' => ['id' => (string) $warehouse->id, 'code' => $warehouse->code, 'name' => $warehouse->name],
            'categories' => ProductCategory::query()->orderBy('name')->get()->map(static fn (ProductCategory $category): array => ['id' => (string) $category->id, 'name' => $category->name, 'parent_id' => $category->parent_id])->values()->all(),
            'products' => $products->map(fn (Product $product): array => $this->productRow($product, $stockItems->get((string) $product->id), $levels->get((string) $product->id), $vatRules))->values()->all(),
            'price_lists' => $this->priceLists($terminal),
            'vat_rules' => $vatRules->map(static fn (VatCode $code): array => [
                'id' => (string) $code->id,
                'code' => $code->code,
                'rate' => PosMoney::norm((string) ($code->tax_rate_percent ?? $code->rate)),
                'country' => $code->country_iso,
                'nature' => $code->nature,
            ])->values()->all(),
            'customers' => Contact::query()->where('type', 'customer')->whereNull('anonymized_at')->orderBy('company_name')->limit(self::CUSTOMER_LIMIT)->get()->map(fn (Contact $contact): array => $this->customers->row($contact))->values()->all(),
            'lots' => $this->lots($stockItems),
            'serials' => $this->serials($stockItems, (string) $warehouse->id),
            'loyalty' => ['point_value' => $settings->loyaltyPointValue],
        ];
    }

    /**
     * @param  array<string, mixed>|null  $level
     * @param  Collection<int, VatCode>  $vatRules
     * @return array<string, mixed>
     */
    private function productRow(Product $product, ?StockItem $item, ?array $level, Collection $vatRules): array
    {
        $rate = PosMoney::norm((string) $product->tax_rate);
        $vat = $vatRules->first(static fn (VatCode $code): bool => PosMoney::cmp(PosMoney::norm((string) ($code->tax_rate_percent ?? $code->rate)), $rate) === 0);
        $barcodes = array_values(array_unique(array_filter([$product->barcode, $item?->barcode_ean13, $item?->barcode_custom], static fn (mixed $code): bool => is_string($code) && $code !== '')));

        return [
            'id' => (string) $product->id,
            'sku' => $product->sku,
            'name' => $product->name,
            'barcode' => $barcodes[0] ?? null,
            'barcodes' => $barcodes,
            'category_id' => $product->category_id,
            'unit_price_net' => PosMoney::norm((string) $product->sale_price, 4),
            'vat_rate' => $rate,
            'vat_rate_id' => $vat instanceof VatCode ? (string) $vat->id : null,
            'track_inventory' => (bool) $product->track_inventory,
            'tracking_type' => $item->tracking_type ?? 'none',
            'stock_quantity' => PosMoney::norm((string) ($level['available'] ?? 0), 4),
            'uom' => $product->unit_measure,
            'image_url' => null,
            'parent_id' => $product->parent_id,
            'is_variant' => (bool) $product->is_variant,
        ];
    }

    /**
     * The lists a till can use (the terminal list, the default list and the lists of customers), each with its own items and the items it inherits
     * from its parent lists, already adjusted by the percentage of each child.
     *
     * @return list<array<string, mixed>>
     */
    private function priceLists(PosTerminal $terminal): array
    {
        $ids = array_filter([$terminal->default_price_list_id, ...Contact::query()->whereNotNull('price_list_id')->distinct()->pluck('price_list_id')->all()]);
        $lists = PriceList::query()
            ->where('is_active', true)
            ->where(static fn ($query) => $query->where('is_default', true)->orWhereIn('id', $ids))
            ->get();

        return $lists->map(function (PriceList $list): array {
            $items = [];
            $factor = '1';
            $current = $list;
            $seen = [];

            while ($current instanceof PriceList && ! isset($seen[$current->id])) {
                $seen[$current->id] = true;

                foreach (PriceListItem::query()->where('price_list_id', $current->id)->get() as $item) {
                    $key = $item->product_id.'|'.PosMoney::norm((string) $item->min_quantity, 4);
                    $items[$key] ??= [
                        'product_id' => (string) $item->product_id,
                        'price' => PosMoney::norm(bcmul((string) $item->price, $factor, 6), 4),
                        'min_quantity' => PosMoney::norm((string) $item->min_quantity, 4),
                    ];
                }

                if ($current->parent_price_list_id === null) {
                    break;
                }

                $factor = bcmul($factor, bcdiv(bcadd('100', (string) ($current->price_adjustment_percent ?? '0'), 4), '100', 8), 8);
                $current = PriceList::query()->where('is_active', true)->find($current->parent_price_list_id);
            }

            return [
                'id' => (string) $list->id,
                'name' => $list->name,
                'currency' => $list->currency,
                'is_default' => (bool) $list->is_default,
                'items' => array_values($items),
            ];
        })->values()->all();
    }

    /**
     * @param  Collection<string, StockItem>  $stockItems
     * @return list<array<string, mixed>>
     */
    private function lots(Collection $stockItems): array
    {
        $itemToProduct = $stockItems->where('tracking_type', 'lot')->mapWithKeys(static fn (StockItem $item): array => [(string) $item->id => (string) $item->product_id]);

        if ($itemToProduct->isEmpty()) {
            return [];
        }

        $onHand = DB::table('stock_quants')->whereNull('deleted_at')->whereNotNull('lot_id')->groupBy('lot_id')->selectRaw('lot_id, SUM(quantity_on_hand) AS quantity')->pluck('quantity', 'lot_id');

        return StockLot::query()
            ->whereIn('stock_item_id', $itemToProduct->keys())
            ->where('is_quarantined', false)
            ->whereNotIn('compliance_status', ['quarantine', 'blocked', 'expired'])
            ->where(static fn ($query) => $query->whereNull('expiration_date')->orWhereDate('expiration_date', '>=', today()->toDateString()))
            ->orderBy('expiration_date')
            ->get()
            ->filter(static fn (StockLot $lot): bool => (float) ($onHand[(string) $lot->id] ?? 0) > 0)
            ->map(static fn (StockLot $lot): array => [
                'id' => (string) $lot->id,
                'product_id' => $itemToProduct[(string) $lot->stock_item_id],
                'lot_number' => $lot->lot_number,
                'expiration_date' => $lot->expiration_date?->toDateString(),
                'quantity' => PosMoney::norm((string) $onHand[(string) $lot->id], 4),
            ])->values()->all();
    }

    /**
     * @param  Collection<string, StockItem>  $stockItems
     * @return list<array<string, mixed>>
     */
    private function serials(Collection $stockItems, string $warehouseId): array
    {
        $itemToProduct = $stockItems->where('tracking_type', 'serial')->mapWithKeys(static fn (StockItem $item): array => [(string) $item->id => (string) $item->product_id]);

        if ($itemToProduct->isEmpty()) {
            return [];
        }

        return StockSerialNumber::query()
            ->whereIn('stock_item_id', $itemToProduct->keys())
            ->where('status', 'in_stock')
            ->whereNotIn('compliance_status', ['quarantine', 'blocked', 'expired'])
            ->where(static fn ($query) => $query->whereNull('current_warehouse_id')->orWhere('current_warehouse_id', $warehouseId))
            ->orderBy('serial_number')
            ->get()
            ->map(static fn (StockSerialNumber $serial): array => ['id' => (string) $serial->id, 'product_id' => $itemToProduct[(string) $serial->stock_item_id], 'serial_number' => $serial->serial_number])
            ->values()->all();
    }
}
