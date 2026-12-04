<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Create or change the ADR certificate (CFP ADR) of a driver.
 */
final class SaveDriverCertificateRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'employee_id' => ['nullable', 'uuid'],
            'driver_name' => [$required, 'string', 'max:160'],
            'cfp_adr_number' => [$required, 'string', 'max:60'],
            'cfp_adr_classes' => [$required, 'array', 'min:1'],
            'cfp_adr_classes.*' => ['string', 'regex:/^(base|tank|\*|[1-9])$/'],
            'cfp_adr_expiry_date' => [$required, 'date'],
        ];
    }
}
