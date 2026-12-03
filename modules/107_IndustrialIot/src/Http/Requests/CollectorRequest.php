<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Heartbeat of an edge collector and acknowledgement of a downlink command: the gateway by id or code, the command outcome.
 */
final class CollectorRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'gateway_id' => ['nullable', 'uuid'],
            'gateway_code' => ['nullable', 'string', 'max:60'],
            'success' => ['sometimes', 'boolean'],
            'machine_ack_payload' => ['sometimes', 'nullable', 'array'],
        ];
    }
}
