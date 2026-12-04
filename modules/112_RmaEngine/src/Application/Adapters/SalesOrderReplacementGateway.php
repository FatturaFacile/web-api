<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Adapters;

use Modules\Invoicing\Contracts\SalesOrderServiceInterface;
use Modules\RmaEngine\Application\Contracts\ReplacementOrderGateway;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Zero-charge replacement order: a sales order at price 0 for the replacement goods, submitted, approved and with its stock reserved so the
 * warehouse picks it like any other order. The invoicing module never bills it (nothing to invoice at price 0).
 */
final readonly class SalesOrderReplacementGateway implements ReplacementOrderGateway
{
    public function __construct(private SalesOrderServiceInterface $orders) {}

    public function create(RmaAuthorization $rma, array $lines, ?string $userId): GatewayResult
    {
        $order = $this->orders->createOrder([
            'tenant_id' => (string) $rma->tenant_id,
            'contact_id' => (string) $rma->customer_id,
            'currency' => $rma->currency,
            'warehouse_id' => $rma->warehouse_id,
            'notes' => __('rma_errors.settle.replacement_note', ['rma' => $rma->rma_number]),
        ], array_map(static fn (array $line): array => [
            'product_id' => $line['product_id'],
            'description' => $line['description'],
            'quantity' => $line['quantity'],
            'unit_price' => '0',
            'discount_percentage' => '0',
            'tax_rate' => $line['tax_rate'],
        ], $lines));

        if ($userId !== null) {
            $order = $this->orders->submitOrder($order, $userId);
            $order = $this->orders->approveOrder($order, $userId);
            $order = $this->orders->reserveInventoryIn($order, $rma->warehouse_id, $userId);
        }

        return new GatewayResult((string) $order->id, (string) $order->order_number, '0.00', ['status' => (string) $order->status]);
    }
}
