<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\OmnichannelMessaging\Domain\Enums\LinkedEntityType;

final class DispatchMessageRequest extends FormRequest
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
            'template_id' => ['required', 'uuid'],
            'entity_type' => ['required', 'string', Rule::in(LinkedEntityType::values())],
            'entity_id' => ['required', 'uuid'],
            'recipient_phone' => ['nullable', 'string', 'max:30'],
            'account_id' => ['nullable', 'uuid'],
            'variables' => ['sometimes', 'nullable', 'array'],
            'variables.*' => ['nullable', 'string', 'max:300'],
            'attach_pdf' => ['sometimes', 'boolean'],
            'include_payment_link' => ['sometimes', 'boolean'],
        ];
    }
}
