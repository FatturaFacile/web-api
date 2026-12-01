<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;

/**
 * Filters of the access audit log.
 */
final class AccessLogSearchRequest extends FormRequest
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
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'event_type' => ['nullable', Rule::enum(AccessEventType::class)],
            'user_id' => ['nullable', 'uuid'],
            'ip_address' => ['nullable', 'ip'],
            'country_code' => ['nullable', 'string', 'size:2'],
            'client_platform' => ['nullable', Rule::enum(ClientPlatform::class)],
            'sysadmin_only' => ['nullable', 'boolean'],
            'anomaly' => ['nullable', Rule::enum(AccessAnomaly::class)],
            'anomalies_only' => ['nullable', 'boolean'],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
