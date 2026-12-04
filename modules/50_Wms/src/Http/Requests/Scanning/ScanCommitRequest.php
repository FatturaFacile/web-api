<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

/**
 * One step of a guided flow to post. The client event uuid makes the post idempotent: a resend returns the first answer.
 */
final class ScanCommitRequest extends ScanWorkflowRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            ...$this->sharedRules(),
            // A transfer shipment or receipt confirms the lines scanned so far: no scan of its own.
            'scan' => ['required_unless:context.leg,ship,receive', 'nullable', 'string', 'max:1000'],
            'device_uid' => ['required', 'string', 'max:80'],
            'client_event_uuid' => ['required', 'string', 'max:64', 'regex:/^[A-Za-z0-9._:-]+$/'],
            'sequence_number' => ['nullable', 'integer', 'min:0'],
            'scanned_at' => ['nullable', 'date'],
        ];
    }

    /**
     * The event as the ledger takes it.
     *
     * @return array{client_event_uuid: string, device_uid: string, sequence_number: int, scanned_at: ?string, workflow: string, operation: string, payload: array<string, mixed>}
     */
    public function event(string $workflow): array
    {
        $payload = $this->flowPayload();

        return [
            'client_event_uuid' => (string) $payload['client_event_uuid'],
            'device_uid' => (string) $payload['device_uid'],
            'sequence_number' => (int) ($payload['sequence_number'] ?? 0),
            'scanned_at' => $payload['scanned_at'] ?? null,
            'workflow' => $workflow,
            'operation' => 'commit',
            'payload' => $payload,
        ];
    }
}
