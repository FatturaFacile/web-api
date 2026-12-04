<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class SimulateReceivedInvoiceRequest extends FormRequest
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
        return [
            'country_receiver' => ['nullable', 'string', 'size:2', 'alpha'],
            'vatcode_receiver' => ['nullable', 'string', 'max:20'],
            'fiscalcode_receiver' => ['nullable', 'string', 'max:20'],
        ];
    }
}
