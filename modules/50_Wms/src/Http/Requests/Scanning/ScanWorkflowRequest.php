<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Enums\ShortReason;
use Modules\Wms\Scanning\Workflows\TransferWorkflow;

/**
 * Shared payload of the verification and the posting of one scan of a guided flow. The keys a flow needs (order, pick line,
 * count session, load unit, bins...) travel in `context`; only the keys declared here reach the flow.
 */
abstract class ScanWorkflowRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    protected function sharedRules(): array
    {
        return [
            'scan' => ['required', 'string', 'max:1000'],
            'step' => ['nullable', 'string', 'max:30'],
            'device_uid' => ['nullable', 'string', 'max:80'],
            'warehouse_id' => ['nullable', 'uuid', $this->ownRow('warehouses')],
            'quantity' => ['nullable', 'numeric', 'min:0'],
            'context' => ['nullable', 'array'],
            'context.purchase_order_id' => ['nullable', 'uuid'],
            'context.pick_line_id' => ['nullable', 'uuid'],
            'context.session_id' => ['nullable', 'uuid'],
            'context.load_unit_id' => ['nullable', 'uuid'],
            'context.stock_item_id' => ['nullable', 'uuid'],
            'context.lot_id' => ['nullable', 'uuid'],
            'context.bin_code' => ['nullable', 'string', 'max:120'],
            'context.source_bin_code' => ['nullable', 'string', 'max:120'],
            'context.destination_bin_code' => ['nullable', 'string', 'max:120'],
            'context.scanned_quantity' => ['nullable', 'numeric', 'min:0'],
            'context.allow_over_receipt' => ['nullable', 'boolean'],
            'context.allow_override' => ['nullable', 'boolean'],
            'context.create_load_unit' => ['nullable', 'boolean'],
            'context.container_type' => ['nullable', Rule::in(array_map(static fn (ContainerType $type): string => $type->value, ContainerType::cases()))],
            'context.action' => ['nullable', Rule::in(['open', 'pack', 'seal'])],
            'context.gross_weight_kg' => ['nullable', 'numeric', 'gt:0'],
            'context.seal_number' => ['nullable', 'string', 'max:60'],
            'context.short_reason' => ['nullable', Rule::in(ShortReason::values())],
            'context.lot_number' => ['nullable', 'string', 'max:60'],
            'context.expiration_date' => ['nullable', 'date'],
            'context.serial_number' => ['nullable', 'string', 'max:60'],
            'context.delivery_note_ref' => ['nullable', 'string', 'max:80'],
            'context.blind' => ['nullable', 'boolean'],
            'context.leg' => ['nullable', Rule::in(TransferWorkflow::LEGS)],
            'context.transfer_order_id' => ['nullable', 'uuid', $this->ownRow('transfer_orders')],
            'context.final' => ['nullable', 'boolean'],
            'context.damaged_qty' => ['nullable', 'numeric', 'min:0'],
            'context.lines' => ['nullable', 'array', 'max:500'],
            'context.lines.*.stock_item_id' => ['required_with:context.lines', 'uuid'],
            'context.lines.*.lot_id' => ['nullable', 'uuid'],
            'context.lines.*.quantity' => ['nullable', 'numeric', 'min:0'],
            'context.lines.*.damaged_qty' => ['nullable', 'numeric', 'min:0'],
        ];
    }

    /**
     * The payload the flow reads: the declared `context` keys with the scan, step and quantity on top.
     *
     * @return array<string, mixed>
     */
    public function flowPayload(): array
    {
        /** @var array<string, mixed> $validated */
        $validated = $this->validated();
        $context = (array) ($validated['context'] ?? []);
        unset($validated['context']);

        return [...$context, ...array_filter($validated, static fn (mixed $value): bool => $value !== null)];
    }
}
