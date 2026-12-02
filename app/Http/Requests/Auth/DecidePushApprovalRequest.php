<?php

declare(strict_types=1);

namespace App\Http\Requests\Auth;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The answer of the user on the phone to a push approval: approve with the number shown on the sign-in screen, or deny.
 */
class DecidePushApprovalRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'approve' => ['required', 'boolean'],
            'number' => ['nullable', 'required_if:approve,true', 'integer', 'between:10,99'],
        ];
    }
}
