<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Tools;

use App\Models\DeliveryNote;
use App\Models\SalesOrder;
use Illuminate\Support\Collection;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolResult;
use Modules\ConversationalPortalAiBot\Application\Support\ToolSupport;
use Modules\ConversationalPortalAiBot\Domain\Enums\CardType;
use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;
use Modules\Procurement\Models\PurchaseOrder;

/**
 * Orders and shipments of the authenticated account: the sales orders and delivery notes of a customer, the purchase orders and inbound delivery notes
 * of a supplier. Every query is scoped by the tenant and the account of the security context.
 */
final class GetOrderAndShipmentStatusTool implements BotTool
{
    private const int LIMIT = 3;

    public function name(): string
    {
        return 'get_order_and_shipment_status';
    }

    public function description(): string
    {
        return 'Status, carrier, tracking code, expected delivery and lines of the orders of the signed-in account. Optional reference: order or delivery note number; without it the latest orders are returned.';
    }

    public function parameters(): array
    {
        return ['type' => 'object', 'properties' => ['reference' => ['type' => 'string', 'description' => 'Order or delivery note number']], 'required' => []];
    }

    public function roles(): array
    {
        return [PartyRole::Customer, PartyRole::Supplier];
    }

    public function execute(ActorSecurityContext $actor, array $arguments): ToolResult
    {
        $reference = ToolSupport::reference($arguments);

        return $actor->partyRole === PartyRole::Supplier
            ? $this->purchaseOrders($actor, $reference)
            : $this->salesOrders($actor, $reference);
    }

    private function salesOrders(ActorSecurityContext $actor, ?string $reference): ToolResult
    {
        $notes = fn () => DeliveryNote::query()->where('tenant_id', $actor->tenantId)->where('contact_id', $actor->accountId)->whereNull('cancelled_at');

        $orders = SalesOrder::query()
            ->where('tenant_id', $actor->tenantId)
            ->where('contact_id', $actor->accountId)
            ->where('status', '!=', 'draft')
            ->when($reference !== null, fn ($query) => $query->where(fn ($inner) => $inner
                ->where('order_number', $reference)
                ->orWhereIn('id', $notes()->where('ddt_number', $reference)->select('sales_order_id'))))
            ->with('items')
            ->latest('date')
            ->limit(self::LIMIT)
            ->get();

        if ($orders->isEmpty()) {
            return ToolResult::empty('portal_chatbot.reply.orders_none', ['reference' => $reference ?? '']);
        }

        $shipments = $notes()->whereIn('sales_order_id', $orders->pluck('id'))->get()->groupBy('sales_order_id');
        $facts = [];
        $cards = [];
        $data = [];

        foreach ($orders as $order) {
            /** @var Collection<int, DeliveryNote> $orderShipments */
            $orderShipments = $shipments->get($order->id, collect());
            $shipment = $orderShipments->sortByDesc('date')->first();
            $eta = $order->confirmed_delivery_date ?? $order->requested_delivery_date ?? $order->due_date;
            $status = $shipment?->delivered_at !== null ? 'delivered' : (string) $order->status;
            $currency = (string) $order->currency;
            $total = (float) $order->total_gross;

            $facts[] = new VerifiedFact(FactKind::Reference, (string) $order->order_number, 'order', 'order');
            $facts[] = new VerifiedFact(FactKind::Money, $total, 'order_total', 'order');
            $facts[] = new VerifiedFact(FactKind::Status, $status, 'order_status', 'order');

            $lines = [];

            foreach ($order->items as $item) {
                $lines[] = ['description' => (string) $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price];
                $facts[] = new VerifiedFact(FactKind::Quantity, (float) $item->quantity, 'line_quantity', 'order');
                $facts[] = new VerifiedFact(FactKind::Money, (float) $item->unit_price, 'line_unit_price', 'order');
            }

            $tracking = $shipment === null ? null : [
                'ddt_number' => (string) $shipment->ddt_number,
                'carrier' => $shipment->courier ?? $shipment->carrier_name,
                'tracking_number' => $shipment->tracking_number,
                'tracking_url' => $shipment->carrier_tracking_url,
                'shipping_status' => (string) $shipment->shipping_status,
                'shipped_at' => ToolSupport::dateTime($shipment->shipped_at),
                'delivered_at' => ToolSupport::dateTime($shipment->delivered_at),
            ];

            $entry = [
                'kind' => 'sales_order',
                'order_number' => (string) $order->order_number,
                'date' => ToolSupport::date($order->date),
                'status' => $status,
                'fulfillment_status' => (string) $order->fulfillment_status,
                'currency' => $currency,
                'total' => $total,
                'eta' => ToolSupport::date($eta),
                'lines' => $lines,
                'shipment' => $tracking,
            ];

            $data[] = $entry;
            $cards[] = ['type' => CardType::OrderShipmentCard->value, 'payload' => $entry + ['timeline' => $this->timeline($entry)]];
        }

        return $this->result($data, $facts, $cards);
    }

    private function purchaseOrders(ActorSecurityContext $actor, ?string $reference): ToolResult
    {
        $notes = fn () => DeliveryNote::query()->where('tenant_id', $actor->tenantId)->where('supplier_id', $actor->accountId)->whereNull('cancelled_at');

        $orders = PurchaseOrder::query()
            ->where('tenant_id', $actor->tenantId)
            ->where('supplier_id', $actor->accountId)
            ->where('status', '!=', 'draft')
            ->when($reference !== null, fn ($query) => $query->where(fn ($inner) => $inner->where('po_number', $reference)->orWhere('order_number', $reference)))
            ->with('lines')
            ->latest('date')
            ->limit(self::LIMIT)
            ->get();

        if ($orders->isEmpty()) {
            return ToolResult::empty('portal_chatbot.reply.orders_none', ['reference' => $reference ?? '']);
        }

        $inbound = $notes()->latest('date')->limit(5)->get();
        $facts = [];
        $cards = [];
        $data = [];

        foreach ($orders as $order) {
            $number = (string) ($order->po_number ?? $order->order_number);
            $total = (float) ($order->total_amount ?: $order->total_gross);
            $eta = $order->expected_delivery_date ?? $order->delivery_due_date;

            $facts[] = new VerifiedFact(FactKind::Reference, $number, 'order', 'order');
            $facts[] = new VerifiedFact(FactKind::Money, $total, 'order_total', 'order');
            $facts[] = new VerifiedFact(FactKind::Status, (string) $order->status, 'order_status', 'order');

            $lines = [];

            foreach ($order->lines as $line) {
                $lines[] = ['description' => (string) $line->description, 'quantity' => (float) $line->quantity_ordered, 'unit_price' => (float) $line->unit_price];
                $facts[] = new VerifiedFact(FactKind::Quantity, (float) $line->quantity_ordered, 'line_quantity', 'order');
                $facts[] = new VerifiedFact(FactKind::Money, (float) $line->unit_price, 'line_unit_price', 'order');
            }

            $shipment = $inbound->first();
            $entry = [
                'kind' => 'purchase_order',
                'order_number' => $number,
                'date' => ToolSupport::date($order->date),
                'status' => (string) $order->status,
                'fulfillment_status' => (string) $order->status,
                'currency' => (string) $order->currency,
                'total' => $total,
                'eta' => ToolSupport::date($eta),
                'lines' => $lines,
                'shipment' => $shipment === null ? null : [
                    'ddt_number' => (string) $shipment->ddt_number,
                    'carrier' => $shipment->courier ?? $shipment->carrier_name,
                    'tracking_number' => $shipment->tracking_number,
                    'tracking_url' => $shipment->carrier_tracking_url,
                    'shipping_status' => (string) $shipment->shipping_status,
                    'shipped_at' => ToolSupport::dateTime($shipment->shipped_at),
                    'delivered_at' => ToolSupport::dateTime($shipment->delivered_at),
                ],
            ];

            $data[] = $entry;
            $cards[] = ['type' => CardType::OrderShipmentCard->value, 'payload' => $entry + ['timeline' => $this->timeline($entry)]];
        }

        return $this->result($data, $facts, $cards);
    }

    /**
     * @param  list<array<string, mixed>>  $data
     * @param  list<VerifiedFact>  $facts
     * @param  list<array<string, mixed>>  $cards
     */
    private function result(array $data, array $facts, array $cards): ToolResult
    {
        $first = $data[0];
        $shipment = $first['shipment'] ?? null;

        return new ToolResult(true, ['orders' => $data], $facts, $cards, [], [
            'key' => $shipment !== null && ($shipment['tracking_number'] ?? null) !== null ? 'portal_chatbot.reply.orders_tracking' : 'portal_chatbot.reply.orders',
            'params' => [
                'count' => count($data),
                'order' => (string) $first['order_number'],
                'status' => ToolSupport::statusLabel((string) $first['status']),
                'total' => ToolSupport::money($first['total'], (string) $first['currency']),
                'eta' => (string) ($first['eta'] ?? '-'),
                'carrier' => (string) ($shipment['carrier'] ?? '-'),
                'tracking' => (string) ($shipment['tracking_number'] ?? '-'),
            ],
        ]);
    }

    /**
     * @param  array<string, mixed>  $entry
     * @return list<array{step: string, done: bool}>
     */
    private function timeline(array $entry): array
    {
        $status = (string) $entry['status'];
        $shipment = $entry['shipment'] ?? null;
        $shipped = $shipment !== null && ($shipment['shipped_at'] ?? null) !== null || in_array($status, ['shipped', 'delivered', 'completed', 'closed'], true);
        $delivered = $status === 'delivered' || ($shipment['delivered_at'] ?? null) !== null;

        return [
            ['step' => 'confirmed', 'done' => ! in_array($status, ['draft', 'cancelled'], true)],
            ['step' => 'shipped', 'done' => $shipped],
            ['step' => 'delivered', 'done' => $delivered],
        ];
    }
}
