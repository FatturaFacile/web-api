<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Tools;

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolResult;
use Modules\ConversationalPortalAiBot\Application\Support\ToolSupport;
use Modules\ConversationalPortalAiBot\Domain\Enums\CardType;
use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\Invoicing\Models\SalesPriceListItem;

/**
 * Real-time availability and price of a catalogue item. A customer gets the net price of the price list assigned to them; a guest only sees the public
 * list price. The figures come from the stock quants and the price lists of the transactional database.
 */
final class CheckItemStockAndPricingTool implements BotTool
{
    private const int LIMIT = 3;

    public function name(): string
    {
        return 'check_item_stock_and_pricing';
    }

    public function description(): string
    {
        return 'Available quantity and verified unit price of a catalogue item, by SKU or name. Optional quantity for the price break.';
    }

    public function parameters(): array
    {
        return [
            'type' => 'object',
            'properties' => [
                'sku' => ['type' => 'string', 'description' => 'SKU or product name'],
                'quantity' => ['type' => 'number', 'description' => 'Quantity to price'],
            ],
            'required' => ['sku'],
        ];
    }

    public function roles(): array
    {
        return [PartyRole::Customer, PartyRole::Guest];
    }

    public function execute(ActorSecurityContext $actor, array $arguments): ToolResult
    {
        $term = ToolSupport::reference($arguments, 'sku');
        $quantity = max(1.0, (float) ($arguments['quantity'] ?? 1));

        if ($term === null) {
            return ToolResult::empty('portal_chatbot.reply.stock_none', ['sku' => '']);
        }

        $products = Product::query()
            ->where('tenant_id', $actor->tenantId)
            ->where('is_active', true)
            ->where(fn ($query) => $query->where('sku', $term)->orWhereRaw('LOWER(name) LIKE ?', ['%'.mb_strtolower($term).'%']))
            ->orderByRaw('CASE WHEN sku = ? THEN 0 ELSE 1 END', [$term])
            ->limit(self::LIMIT)
            ->get();

        if ($products->isEmpty()) {
            return ToolResult::empty('portal_chatbot.reply.stock_none', ['sku' => $term]);
        }

        $currency = (string) (Tenant::query()->whereKey($actor->tenantId)->value('default_currency') ?? 'EUR');
        $priceListId = $actor->partyRole === PartyRole::Customer
            ? Contact::query()->where('tenant_id', $actor->tenantId)->whereKey($actor->accountId)->value('price_list_id')
            : null;

        $facts = [];
        $cards = [];
        $data = [];

        foreach ($products as $product) {
            [$unitPrice, $priceKind] = $this->unitPrice($product, $priceListId === null ? null : (string) $priceListId, $quantity);
            $available = $product->track_inventory ? $this->available($actor->tenantId, (string) $product->id) : null;
            $list = (float) $product->sale_price;

            $facts[] = new VerifiedFact(FactKind::Reference, (string) $product->sku, 'sku', 'item');
            $facts[] = new VerifiedFact(FactKind::Money, $unitPrice, 'unit_price', 'item');

            if ($available !== null) {
                $facts[] = new VerifiedFact(FactKind::Quantity, $available, 'available_qty', 'item');
            }

            $discount = $priceKind === 'price_list' && $list > 0 && $unitPrice < $list ? round((1 - $unitPrice / $list) * 100, 2) : null;

            if ($discount !== null) {
                $facts[] = new VerifiedFact(FactKind::Percent, $discount, 'discount', 'item');
                $facts[] = new VerifiedFact(FactKind::Money, $list, 'list_price', 'item');
            }

            $entry = [
                'sku' => (string) $product->sku,
                'name' => (string) $product->name,
                'unit_measure' => (string) $product->unit_measure,
                'currency' => $currency,
                'unit_price' => $unitPrice,
                'price_kind' => $priceKind,
                'list_price' => $list,
                'discount_percent' => $discount,
                'available_qty' => $available,
                'tracked' => (bool) $product->track_inventory,
                'in_stock' => $available === null ? null : $available > 0,
            ];

            $data[] = $entry;
            $cards[] = ['type' => CardType::StockAvailabilityCard->value, 'payload' => $entry];
        }

        $first = $data[0];
        $key = $first['available_qty'] === null ? 'portal_chatbot.reply.stock_untracked' : ($first['in_stock'] ? 'portal_chatbot.reply.stock' : 'portal_chatbot.reply.stock_out');

        return new ToolResult(true, ['items' => $data], $facts, $cards, [], [
            'key' => $key,
            'params' => [
                'name' => (string) $first['name'],
                'sku' => (string) $first['sku'],
                'price' => ToolSupport::money($first['unit_price'], $currency),
                'available' => $first['available_qty'] === null ? '-' : ToolSupport::quantity($first['available_qty']),
            ],
        ]);
    }

    /**
     * Net price of the customer's price list for the quantity (the best matching price break), else the public list price.
     *
     * @return array{0: float, 1: string}
     */
    private function unitPrice(Product $product, ?string $priceListId, float $quantity): array
    {
        if ($priceListId !== null) {
            $today = now()->toDateString();
            $item = SalesPriceListItem::query()
                ->where('price_list_id', $priceListId)
                ->where('product_id', $product->id)
                ->where('min_quantity', '<=', $quantity)
                ->where(fn ($query) => $query->whereNull('valid_from')->orWhere('valid_from', '<=', $today))
                ->where(fn ($query) => $query->whereNull('valid_to')->orWhere('valid_to', '>=', $today))
                ->orderByDesc('min_quantity')
                ->first();

            if ($item !== null) {
                return [(float) $item->price, 'price_list'];
            }
        }

        return [(float) $product->sale_price, 'list'];
    }

    private function available(string $tenantId, string $productId): float
    {
        $itemIds = StockItem::query()->where('tenant_id', $tenantId)->where('product_id', $productId)->pluck('id');

        if ($itemIds->isEmpty()) {
            return 0.0;
        }

        $quants = StockQuant::query()->where('tenant_id', $tenantId)->whereIn('stock_item_id', $itemIds)->get(['quantity_on_hand', 'quantity_reserved']);

        return max(0.0, (float) $quants->sum(fn (StockQuant $quant): float => (float) $quant->quantity_on_hand - (float) $quant->quantity_reserved));
    }
}
