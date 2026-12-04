<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\FiscalPrinters\Http\Requests\Concerns\ScopesFiscalRules;

final class InitiatePaymentTerminalTransactionRequest extends FormRequest
{
    use ScopesFiscalRules;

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
            'fiscal_device_id' => ['required', 'uuid', $this->existsInTenant('fiscal_printer_devices')],
            'pos_order_id' => ['nullable', 'uuid', $this->existsInTenant('pos_sales')],
            'amount' => ['required', 'numeric', 'gt:0', 'max:99999999'],
            'currency' => ['nullable', 'string', 'size:3', 'alpha'],
        ];
    }
}
