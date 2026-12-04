<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Picking\Enums\ShortReason;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Workflows\TransferWorkflow;

/**
 * The queue of a terminal: scan events scanned while offline, each with its client uuid, device, sequence number and the UTC time
 * of the scan. The server applies them in order; a duplicate returns its first answer.
 */
final class SyncPushRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'events' => ['required', 'array', 'min:1', 'max:500'],
            'events.*.client_event_uuid' => ['required', 'string', 'max:64', 'regex:/^[A-Za-z0-9._:-]+$/', 'distinct'],
            'events.*.device_uid' => ['required', 'string', 'max:80'],
            'events.*.sequence_number' => ['required', 'integer', 'min:0'],
            'events.*.scanned_at' => ['required', 'date'],
            'events.*.workflow' => ['required', Rule::in(ScanWorkflow::guided())],
            'events.*.operation' => ['nullable', Rule::in(['commit', 'burst'])],
            'events.*.payload' => ['required', 'array'],
            'events.*.payload.scan' => ['nullable', 'string', 'max:1000'],
            'events.*.payload.step' => ['nullable', 'string', 'max:30'],
            'events.*.payload.quantity' => ['nullable', 'numeric', 'min:0'],
            'events.*.payload.purchase_order_id' => ['nullable', 'uuid'],
            'events.*.payload.pick_line_id' => ['nullable', 'uuid'],
            'events.*.payload.session_id' => ['nullable', 'uuid'],
            'events.*.payload.load_unit_id' => ['nullable', 'uuid'],
            'events.*.payload.stock_item_id' => ['nullable', 'uuid'],
            'events.*.payload.lot_id' => ['nullable', 'uuid'],
            'events.*.payload.bin_code' => ['nullable', 'string', 'max:120'],
            'events.*.payload.source_bin_code' => ['nullable', 'string', 'max:120'],
            'events.*.payload.destination_bin_code' => ['nullable', 'string', 'max:120'],
            'events.*.payload.allow_over_receipt' => ['nullable', 'boolean'],
            'events.*.payload.allow_override' => ['nullable', 'boolean'],
            'events.*.payload.create_load_unit' => ['nullable', 'boolean'],
            'events.*.payload.container_type' => ['nullable', Rule::in(array_map(static fn (ContainerType $type): string => $type->value, ContainerType::cases()))],
            'events.*.payload.action' => ['nullable', Rule::in(['open', 'pack', 'seal'])],
            'events.*.payload.gross_weight_kg' => ['nullable', 'numeric', 'gt:0'],
            'events.*.payload.seal_number' => ['nullable', 'string', 'max:60'],
            'events.*.payload.short_reason' => ['nullable', Rule::in(ShortReason::values())],
            'events.*.payload.lot_number' => ['nullable', 'string', 'max:60'],
            'events.*.payload.expiration_date' => ['nullable', 'date'],
            'events.*.payload.serial_number' => ['nullable', 'string', 'max:60'],
            'events.*.payload.delivery_note_ref' => ['nullable', 'string', 'max:80'],
            'events.*.payload.mode' => ['nullable', Rule::in(['add', 'set'])],
            'events.*.payload.blind' => ['nullable', 'boolean'],
            'events.*.payload.leg' => ['nullable', Rule::in(TransferWorkflow::LEGS)],
            'events.*.payload.transfer_order_id' => ['nullable', 'uuid'],
            'events.*.payload.final' => ['nullable', 'boolean'],
            'events.*.payload.damaged_qty' => ['nullable', 'numeric', 'min:0'],
            'events.*.payload.lines' => ['nullable', 'array', 'max:500'],
            'events.*.payload.lines.*.stock_item_id' => ['required_with:events.*.payload.lines', 'uuid'],
            'events.*.payload.lines.*.lot_id' => ['nullable', 'uuid'],
            'events.*.payload.lines.*.quantity' => ['nullable', 'numeric', 'min:0'],
            'events.*.payload.lines.*.damaged_qty' => ['nullable', 'numeric', 'min:0'],
            'events.*.payload.scans' => ['nullable', 'array', 'max:2000'],
            'events.*.payload.scans.*.scan' => ['required_with:events.*.payload.scans', 'string', 'max:1000'],
            'events.*.payload.scans.*.quantity' => ['nullable', 'numeric', 'min:0'],
        ];
    }

    /**
     * The events as the ledger takes them (only the declared payload keys).
     *
     * @return list<array{client_event_uuid: string, device_uid: string, sequence_number: int, scanned_at: string, workflow: string, operation: string, payload: array<string, mixed>}>
     */
    public function events(): array
    {
        /** @var list<array<string, mixed>> $events */
        $events = $this->validated('events');

        return array_map(static fn (array $event): array => [
            'client_event_uuid' => (string) $event['client_event_uuid'],
            'device_uid' => (string) $event['device_uid'],
            'sequence_number' => (int) $event['sequence_number'],
            'scanned_at' => (string) $event['scanned_at'],
            'workflow' => (string) $event['workflow'],
            'operation' => (string) ($event['operation'] ?? 'commit'),
            'payload' => (array) $event['payload'],
        ], $events);
    }
}
