<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Check a prepared set out of the hotel.
 */
final class CheckOutTireSetRequest extends FormRequest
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
        return ['notes' => ['nullable', 'string', 'max:1000']];
    }
}
