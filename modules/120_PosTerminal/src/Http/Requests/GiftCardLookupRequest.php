<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Lookup of a gift card by its code.
 */
final class GiftCardLookupRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return ['code' => ['required', 'string', 'max:64']];
    }
}
