<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * LOTO permit sign-off: the steps checked, the padlock, the photos and the signature of the person who locked the machine out.
 */
final class SignLotoRequest extends FormRequest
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
            'completed_steps' => ['required', 'array'],
            'completed_steps.*' => ['integer', 'min:1'],
            'padlock_reference' => ['nullable', 'string', 'max:120'],
            'photo_references' => ['nullable', 'array', 'max:20'],
            'photo_references.*' => ['string', 'max:500'],
            'signature' => ['required', 'string', 'min:2', 'max:200'],
        ];
    }
}
