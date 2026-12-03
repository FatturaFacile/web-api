<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * A burst of count scans: barcodes, GS1 codes or RFID EPCs, each adding one unit (or the count of its code) to the count
 * line of the bin, or - in "set" mode - replacing the count with a typed quantity.
 */
final class ScanBurstRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'device_uid' => ['required', 'string', 'max:80'],
            'client_event_uuid' => ['required', 'string', 'max:64', 'regex:/^[A-Za-z0-9._:-]+$/'],
            'sequence_number' => ['nullable', 'integer', 'min:0'],
            'scanned_at' => ['nullable', 'date'],
            'bin_code' => ['nullable', 'string', 'max:120'],
            'mode' => ['nullable', Rule::in(['add', 'set'])],
            'blind' => ['nullable', 'boolean'],
            'scans' => ['required', 'array', 'min:1', 'max:2000'],
            'scans.*.scan' => ['required', 'string', 'max:1000'],
            'scans.*.quantity' => ['nullable', 'numeric', 'min:0'],
        ];
    }

    /**
     * The event as the ledger takes it.
     *
     * @return array{client_event_uuid: string, device_uid: string, sequence_number: int, scanned_at: ?string, workflow: string, operation: string, payload: array<string, mixed>}
     */
    public function event(string $sessionId): array
    {
        /** @var array<string, mixed> $validated */
        $validated = $this->validated();

        return [
            'client_event_uuid' => (string) $validated['client_event_uuid'],
            'device_uid' => (string) $validated['device_uid'],
            'sequence_number' => (int) ($validated['sequence_number'] ?? 0),
            'scanned_at' => $validated['scanned_at'] ?? null,
            'workflow' => 'inventory_count',
            'operation' => 'burst',
            'payload' => [...array_filter($validated, static fn (mixed $value): bool => $value !== null), 'session_id' => $sessionId],
        ];
    }
}
