<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Items declared lost: custody closed and buyout billing prepared. */
final class LostRequest extends FormRequest
{
    use RtiRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->counterpartyRules(false) + ['movement_date' => ['nullable', 'date'], 'notes' => ['nullable', 'string', 'max:2000']] + $this->itemRules();
    }
}
