<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Certified reply to an act: subject, body, recipients (the sender of the act by default) and attachments (multipart).
 */
final class ReplyRequest extends FormRequest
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
            'subject' => ['required', 'string', 'max:255'],
            'body' => ['required', 'string', 'max:50000'],
            'template_id' => ['nullable', 'uuid'],
            'to_addresses' => ['nullable', 'array', 'max:20'],
            'to_addresses.*' => ['email', 'max:190'],
            'attachments' => ['nullable', 'array', 'max:10'],
            'attachments.*' => ['file', 'max:20480'],
        ];
    }
}
