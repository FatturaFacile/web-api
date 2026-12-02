<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\ReadingSource;

/** A batch of readings sent by an IoT gateway or a MES. */
final class TelemetryBatchRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'readings' => ['required', 'array', 'min:1', 'max:500'],
            'readings.*.asset_id' => ['nullable', 'uuid'],
            'readings.*.asset_code' => ['nullable', 'string', 'max:60'],
            'readings.*.barcode' => ['nullable', 'string', 'max:120'],
            'readings.*.reading_value' => ['required', 'numeric', 'min:0'],
            'readings.*.recorded_at' => ['nullable', 'date'],
            'readings.*.source' => ['nullable', Rule::in(ReadingSource::values())],
            'readings.*.external_ref' => ['nullable', 'string', 'max:120'],
            'readings.*.notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
