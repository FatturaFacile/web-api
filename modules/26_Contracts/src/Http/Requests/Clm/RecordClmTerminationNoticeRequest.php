<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Requests\Clm;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class RecordClmTerminationNoticeRequest extends FormRequest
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
            'notice_sent_date' => ['required', 'date'],
            'notice_method' => ['required', 'string', Rule::in(['PEC', 'RegisteredMail', 'Email', 'Portal', 'Courier'])],
            'protocol_reference' => ['nullable', 'string', 'max:120'],
            'attachment_id' => ['nullable', 'uuid'],
            'strict_deadline_check' => ['sometimes', 'boolean'],
        ];
    }
}
