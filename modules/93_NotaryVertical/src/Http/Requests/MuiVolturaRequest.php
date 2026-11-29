<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Cadastral transfer (voltura catastale) reference of a registered deed.
 */
final class MuiVolturaRequest extends FormRequest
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
        return ['reference' => ['required', 'string', 'max:60']];
    }
}
