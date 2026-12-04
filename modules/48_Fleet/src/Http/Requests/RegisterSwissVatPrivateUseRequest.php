<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

/**
 * Registers the VAT of the Swiss private share of a year in the Swiss VAT return module.
 */
final class RegisterSwissVatPrivateUseRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'year' => ['required', 'integer', 'min:2000', 'max:2100'],
        ];
    }
}
