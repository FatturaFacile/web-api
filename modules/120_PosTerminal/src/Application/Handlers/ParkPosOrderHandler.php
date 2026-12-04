<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use App\Models\Contact;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Facades\DB;
use Modules\PosTerminal\Application\Commands\ParkPosOrderCommand;
use Modules\PosTerminal\Application\Services\PosOrderPreparer;
use Modules\PosTerminal\Domain\Enums\DocumentType;
use Modules\PosTerminal\Domain\Enums\OrderStatus;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Models\PosOrder;
use Modules\PosTerminal\Models\PosOrderLine;

/**
 * ParkPosOrderCommand: suspends a cart (upsert by `client_offline_uuid`). A parked order holds neither stock nor payments, so it can be resumed on
 * any terminal of the session or discarded; completing it later reuses the same uuid.
 */
final readonly class ParkPosOrderHandler
{
    public function __construct(private PosOrderPreparer $preparer) {}

    public function handle(ParkPosOrderCommand $command): PosOrder
    {
        $uuid = (string) $command->order['client_offline_uuid'];

        try {
            return DB::transaction(fn (): PosOrder => $this->park($command, $uuid));
        } catch (UniqueConstraintViolationException) {
            return $this->park($command, $uuid);
        }
    }

    private function park(ParkPosOrderCommand $command, string $uuid): PosOrder
    {
        $existing = PosOrder::query()->where('client_offline_uuid', $uuid)->lockForUpdate()->first();

        if ($existing instanceof PosOrder && ! $existing->status->isOpenCart()) {
            throw PosException::because('order_already_completed', ['number' => (string) $existing->order_number], 409);
        }

        // A cart is parked before the customer or the document are chosen: they are checked at checkout.
        $input = ['document_type' => DocumentType::RECEIPT->value] + $command->order;
        $input['document_type'] = DocumentType::RECEIPT->value;
        $prepared = $this->preparer->prepare($input);
        $built = $prepared['built'];
        $session = $prepared['session'];
        $customer = $prepared['customer'];

        $attributes = [
            'customer_id' => $customer instanceof Contact ? $customer->id : null,
            'price_list_id' => $built['price_list_id'],
            'subtotal_net' => $built['subtotal_net'],
            'total_vat' => $built['total_vat'],
            'total_gross' => $built['total_gross'],
            'cash_rounding_adjustment' => '0.00',
            'change_given' => '0.00',
            'status' => OrderStatus::PARKED,
            'document_type' => DocumentType::RECEIPT,
            'issued_at' => $command->order['issued_at'] ?? now(),
            'note' => $command->order['note'] ?? null,
            'table_label' => $command->order['table_label'] ?? null,
        ];

        if ($existing instanceof PosOrder) {
            $existing->update($attributes);
            $existing->lines()->delete();
            $order = $existing;
        } else {
            $order = PosOrder::create($attributes + [
                'tenant_id' => $session->tenant_id,
                'pos_session_id' => $session->id,
                'client_offline_uuid' => $uuid,
                'created_by' => $command->userId,
            ]);
        }

        foreach ($built['lines'] as $line) {
            PosOrderLine::create($line + ['tenant_id' => $session->tenant_id, 'pos_order_id' => $order->id]);
        }

        return $order->refresh()->load(['lines', 'payments']);
    }
}
