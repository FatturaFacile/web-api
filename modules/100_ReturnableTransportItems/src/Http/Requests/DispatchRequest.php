<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Dispatch of returnable items to a customer, supplier or carrier. */
final class DispatchRequest extends FormRequest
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
        return $this->counterpartyRules() + $this->movementHeaderRules() + $this->loadRules() + $this->itemRules();
    }
}
