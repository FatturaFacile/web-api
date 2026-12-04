<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\RmaEngine\Application\Support\ReturnSource;
use Modules\RmaEngine\Domain\Enums\ReturnChannel;
use Modules\RmaEngine\Domain\Enums\ReturnReasonCode;

final class CreateRmaRequest extends FormRequest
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
            'customer_id' => ['required', 'uuid'],
            'return_channel' => ['required', Rule::in(ReturnChannel::values())],
            'source_type' => ['required', Rule::in([ReturnSource::Invoice, ReturnSource::SalesOrder, ReturnSource::PosSale])],
            'source_id' => ['required', 'uuid'],
            'legal_entity_id' => ['nullable', 'uuid'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'override_window' => ['sometimes', 'boolean'],
            'lines' => ['required', 'array', 'min:1', 'max:200'],
            'lines.*.source_line_id' => ['required', 'uuid'],
            'lines.*.requested_qty' => ['required', 'numeric', 'gt:0'],
            'lines.*.return_reason_code' => ['required', Rule::in(ReturnReasonCode::values())],
            'lines.*.lot_number' => ['nullable', 'string', 'max:80'],
            'lines.*.serial_number' => ['nullable', 'string', 'max:80'],
            'lines.*.photo_attachments' => ['nullable', 'array', 'max:10'],
            'lines.*.photo_attachments.*.path' => ['required', 'string', 'max:300'],
            'lines.*.photo_attachments.*.name' => ['nullable', 'string', 'max:200'],
            'lines.*.photo_attachments.*.kind' => ['nullable', Rule::in(['customer', 'warehouse'])],
        ];
    }
}
