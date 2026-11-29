<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Rejection of a MUI by the authority, with the reason.
 */
final class MuiRejectRequest extends FormRequest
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
        return ['reason' => ['required', 'string', 'max:2000']];
    }
}
