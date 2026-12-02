<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The reference the channel (Entratel, home banking) gave when the exported F24 flow was submitted.
 */
final class F24SubmitRequest extends FormRequest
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
        return ['reference' => ['nullable', 'string', 'max:60']];
    }
}
