<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\RmaEngine\Domain\Enums\InspectionDisposition;

final class ReceiveInspectRequest extends FormRequest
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
            'source' => ['sometimes', Rule::in(['web', 'wms'])],
            'warehouse_id' => ['nullable', 'uuid'],
            'lines' => ['sometimes', 'array', 'max:200'],
            'lines.*.line_id' => ['required', 'uuid'],
            'lines.*.received_qty' => ['nullable', 'numeric', 'min:0'],
            'lines.*.disposition' => ['nullable', Rule::in(InspectionDisposition::values())],
            'lines.*.supplier_id' => ['nullable', 'uuid'],
            'lines.*.warehouse_id' => ['nullable', 'uuid'],
            'lines.*.notes' => ['nullable', 'string', 'max:2000'],
            'lines.*.photos' => ['nullable', 'array', 'max:10'],
            'lines.*.photos.*.path' => ['required', 'string', 'max:300'],
            'lines.*.photos.*.name' => ['nullable', 'string', 'max:200'],
            'lines.*.photos.*.kind' => ['nullable', Rule::in(['customer', 'warehouse'])],
        ];
    }
}
