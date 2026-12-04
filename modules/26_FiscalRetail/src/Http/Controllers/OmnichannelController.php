<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\PosSale;
use App\Models\PosSession;
use App\Models\PosTerminal;
use App\Services\Inventory\StockService;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\FiscalRetail\Events\OrderPlaced;
use Modules\FiscalRetail\Http\Requests\StockReservationRequest;
use Modules\FiscalRetail\Http\Resources\RetailChannelEventResource;
use Modules\FiscalRetail\Http\Resources\RetailStockReservationResource;
use Modules\FiscalRetail\Models\RetailChannelEvent;
use Modules\FiscalRetail\Models\RetailGiftCard;
use Modules\FiscalRetail\Models\RetailPromotion;
use Modules\FiscalRetail\Models\RetailStockReservation;
use Modules\FiscalRetail\Models\RetailSyncConflict;
use Modules\FiscalRetail\Services\ChannelEventPublisher;
use Modules\FiscalRetail\Services\OmnichannelCatalogService;
use Modules\FiscalRetail\Services\PromotionEngine;
use Modules\FiscalRetail\Services\StockReservationService;
use OpenApi\Attributes as OA;

/**
 * What the till and the web shops share: the catalogue with prices, promotions and sellable stock, the stock holds of the
 * channels, the feed of channel events and the overview of the retail hub.
 */
final class OmnichannelController extends Controller
{
    #[OA\Get(path: '/api/v1/fiscal-retail/omnichannel/catalog', operationId: 'getRetailOmnichannelCatalog', description: 'Products with the price of the price list (of the till when pos_terminal_id is given), VAT rate, active promotions and the quantity that can still be sold in the warehouse. Filter by search (name, SKU, barcode), category or updated_since for incremental refreshes.', summary: 'Omnichannel catalogue', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 200, description: 'Catalogue'),
    ])]
    public function catalog(Request $request, OmnichannelCatalogService $catalog): JsonResponse
    {
        $this->authorize('viewAny', RetailPromotion::class);

        $validated = $request->validate([
            'pos_terminal_id' => ['nullable', 'uuid'],
            'search' => ['nullable', 'string', 'max:120'],
            'category_id' => ['nullable', 'uuid'],
            'price_list_id' => ['nullable', 'uuid'],
            'warehouse_id' => ['nullable', 'uuid'],
            'updated_since' => ['nullable', 'date'],
            'limit' => ['nullable', 'integer', 'min:1', 'max:500'],
        ]);

        $terminal = isset($validated['pos_terminal_id']) ? PosTerminal::query()->findOrFail($validated['pos_terminal_id']) : null;

        return response()->json($catalog->catalog(
            $terminal,
            $validated['search'] ?? null,
            $validated['category_id'] ?? null,
            $validated['price_list_id'] ?? null,
            $validated['warehouse_id'] ?? null,
            (int) ($validated['limit'] ?? 200),
            $validated['updated_since'] ?? null,
        ));
    }

    #[OA\Get(path: '/api/v1/fiscal-retail/omnichannel/stock', operationId: 'getRetailOmnichannelStock', description: 'Stock levels with what the channels hold and what is left to sell, lowest sellable quantity first.', summary: 'Cross-channel stock levels', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 200, description: 'Stock levels'),
    ])]
    public function stock(Request $request, StockService $stock): JsonResponse
    {
        $this->authorize('viewAny', RetailStockReservation::class);

        $validated = $request->validate(['warehouse_id' => ['nullable', 'uuid'], 'limit' => ['nullable', 'integer', 'min:1', 'max:500']]);
        $warehouseId = $validated['warehouse_id'] ?? null;

        $held = RetailStockReservation::query()
            ->where('status', 'active')
            ->where(fn ($query) => $query->whereNull('expires_at')->orWhere('expires_at', '>', now()))
            ->when($warehouseId !== null, fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->get()
            ->groupBy('product_id');

        $rows = $stock->levels($warehouseId)->map(function (array $level) use ($held): array {
            $byChannel = ($held->get($level['product_id']) ?? collect())
                ->groupBy('channel')
                ->map(static fn ($group): string => number_format((float) $group->sum('quantity'), 4, '.', ''));
            $total = number_format((float) $byChannel->sum(static fn (string $quantity): float => (float) $quantity), 4, '.', '');
            $sellable = bcsub(number_format($level['available'], 4, '.', ''), $total, 4);

            return [
                'product_id' => $level['product_id'],
                'sku' => $level['sku'],
                'name' => $level['name'],
                'on_hand' => $level['on_hand'],
                'reserved' => $level['reserved'],
                'held_by_channel' => $byChannel->all(),
                'held_total' => $total,
                'sellable' => bccomp($sellable, '0', 4) < 0 ? '0.0000' : $sellable,
            ];
        })->sortBy(static fn (array $row): float => (float) $row['sellable'])->take((int) ($validated['limit'] ?? 100))->values();

        return response()->json(['data' => $rows->all()]);
    }

    #[OA\Post(path: '/api/v1/fiscal-retail/omnichannel/reservations', operationId: 'reserveRetailStock', description: 'A channel (web shop, marketplace, click and collect) holds stock for the lines of an order, all or nothing. The hold lasts ttl_minutes (default 30; 0 means until committed or released). Fails with 422 when a line asks for more than can still be sold, so the channel never oversells.', summary: 'Hold stock for an order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 201, description: 'Stock held'),
        new OA\Response(response: 422, description: 'Not enough stock or validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function reserve(StockReservationRequest $request, StockReservationService $reservations, ChannelEventPublisher $events): JsonResponse
    {
        $this->authorize('create', RetailStockReservation::class);
        $data = $request->validated();

        $held = $reservations->reserve($data['lines'], $data['channel'], $data['warehouse_id'] ?? null, $data['reference'], (int) ($data['ttl_minutes'] ?? 30));

        $events->publish(new OrderPlaced(
            (string) $held[0]->tenant_id,
            $data['reference'],
            $data['channel'],
            array_map(static fn (RetailStockReservation $row): array => ['product_id' => (string) $row->product_id, 'quantity' => number_format((float) $row->quantity, 4, '.', '')], $held),
        ));

        return response()->json(['data' => RetailStockReservationResource::collection($held)->resolve()], 201);
    }

    #[OA\Post(path: '/api/v1/fiscal-retail/omnichannel/reservations/{reference}/commit', operationId: 'commitRetailStockReservation', description: 'The order became a sale: its holds end as committed (the sale itself moves the stock).', summary: 'Commit the holds of an order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'reference', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'Number of holds committed'),
    ])]
    public function commit(string $reference, StockReservationService $reservations): JsonResponse
    {
        $this->authorize('create', RetailStockReservation::class);

        return response()->json(['data' => ['reference' => $reference, 'changed' => $reservations->close($reference, 'committed')]]);
    }

    #[OA\Post(path: '/api/v1/fiscal-retail/omnichannel/reservations/{reference}/release', operationId: 'releaseRetailStockReservation', description: 'The order was dropped: its holds are given back and the stock is on sale again.', summary: 'Release the holds of an order', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], parameters: [new OA\Parameter(name: 'reference', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [
        new OA\Response(response: 200, description: 'Number of holds released'),
    ])]
    public function release(string $reference, StockReservationService $reservations): JsonResponse
    {
        $this->authorize('create', RetailStockReservation::class);

        return response()->json(['data' => ['reference' => $reference, 'changed' => $reservations->close($reference, 'released')]]);
    }

    #[OA\Get(path: '/api/v1/fiscal-retail/omnichannel/events', operationId: 'listRetailChannelEvents', description: 'Feed of channel events (pos_sale_completed, session_closed, stock_updated, order_placed), oldest first, read with the cursor of the last event seen (after) so a shop or a till stays in step without missing one.', summary: 'Channel event feed', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 200, description: 'Events and the cursor of the next call'),
    ])]
    public function events(Request $request): JsonResponse
    {
        $this->authorize('viewAny', RetailChannelEvent::class);

        $validated = $request->validate([
            'after' => ['nullable', 'integer', 'min:0'],
            'type' => ['nullable', 'string', 'max:40'],
            'limit' => ['nullable', 'integer', 'min:1', 'max:200'],
            'latest' => ['nullable', 'boolean'],
        ]);
        $limit = (int) ($validated['limit'] ?? 50);

        if ($request->boolean('latest')) {
            $rows = RetailChannelEvent::query()
                ->when(isset($validated['type']), fn ($query) => $query->where('type', $validated['type']))
                ->orderByDesc('id')->limit($limit)->get()->reverse()->values();
        } else {
            $rows = RetailChannelEvent::query()
                ->when(isset($validated['after']), fn ($query) => $query->where('id', '>', $validated['after']))
                ->when(isset($validated['type']), fn ($query) => $query->where('type', $validated['type']))
                ->orderBy('id')->limit($limit)->get();
        }

        return response()->json([
            'data' => RetailChannelEventResource::collection($rows)->resolve(),
            'meta' => ['next_cursor' => $rows->last()?->id ?? ($validated['after'] ?? null)],
        ]);
    }

    #[OA\Get(path: '/api/v1/fiscal-retail/omnichannel/overview', operationId: 'getRetailOmnichannelOverview', description: 'Figures of the retail hub: today takings by channel, open sessions, stock held by channel, active promotions, gift card liability and conflicts waiting for a manager.', summary: 'Retail hub overview', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fiscal Retail'], responses: [
        new OA\Response(response: 200, description: 'Overview'),
    ])]
    public function overview(PromotionEngine $promotions): JsonResponse
    {
        $this->authorize('viewAny', RetailChannelEvent::class);

        $sales = PosSale::query()->where('status', 'completed')->whereDate('created_at', now()->toDateString())->get(['channel', 'total_gross'])->groupBy('channel');
        $held = RetailStockReservation::query()->where('status', 'active')->where(fn ($query) => $query->whereNull('expires_at')->orWhere('expires_at', '>', now()))->get(['channel', 'quantity'])->groupBy('channel');

        return response()->json(['data' => [
            'sales_today' => $sales->map(static fn ($rows, $channel): array => [
                'channel' => (string) $channel,
                'count' => $rows->count(),
                'total_gross' => number_format((float) $rows->sum('total_gross'), 2, '.', ''),
            ])->values()->all(),
            'open_sessions' => PosSession::query()->where('status', 'open')->count(),
            'held_stock' => $held->map(static fn ($rows, $channel): array => [
                'channel' => (string) $channel,
                'quantity' => number_format((float) $rows->sum('quantity'), 4, '.', ''),
            ])->values()->all(),
            'active_promotions' => RetailPromotion::query()->where('is_active', true)->get()->filter(fn (RetailPromotion $promotion): bool => $promotions->isActiveAt($promotion, now()))->count(),
            'gift_card_liability' => number_format((float) RetailGiftCard::query()->where('status', 'active')->sum('balance'), 2, '.', ''),
            'open_conflicts' => RetailSyncConflict::query()->whereNull('resolved_at')->count(),
        ]]);
    }
}
