<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\ReadingSource;

/** One reading sent by an IoT gateway or a MES: the asset is identified by id, code or barcode. */
final class TelemetryReadingRequest extends FormRequest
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
            'asset_id' => ['nullable', 'uuid', 'required_without_all:asset_code,barcode'],
            'asset_code' => ['nullable', 'string', 'max:60'],
            'barcode' => ['nullable', 'string', 'max:120'],
            'reading_value' => ['required', 'numeric', 'min:0'],
            'recorded_at' => ['nullable', 'date'],
            'source' => ['nullable', Rule::in(ReadingSource::values())],
            'external_ref' => ['nullable', 'string', 'max:120'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
