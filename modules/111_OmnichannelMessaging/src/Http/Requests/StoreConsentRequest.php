<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class StoreConsentRequest extends FormRequest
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
            'phone_e164' => ['required', 'string', 'max:30'],
            'channel_type' => ['required', 'string', Rule::in(['whatsapp', 'telegram', 'sms'])],
            'contact_id' => ['nullable', 'uuid'],
            'utility_opt_in' => ['required', 'boolean'],
            'marketing_opt_in' => ['required', 'boolean'],
            'consent_source' => ['required', 'string', 'max:60'],
        ];
    }
}
