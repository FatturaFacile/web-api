<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class ConfirmBridgeReceiptRequest extends FormRequest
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
        return ['raw_device_response' => ['required', 'string', 'max:65535']];
    }
}
