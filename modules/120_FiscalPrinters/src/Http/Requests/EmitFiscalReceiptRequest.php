<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\FiscalPrinters\Http\Requests\Concerns\ReceiptLineRules;
use Modules\FiscalPrinters\Http\Requests\Concerns\ScopesFiscalRules;

/**
 * The body of a receipt to emit or preview. The Lotteria code is checked by the Italian strategy (it needs the tender and the document), so that the
 * message names the rule that was broken.
 */
final class EmitFiscalReceiptRequest extends FormRequest
{
    use ReceiptLineRules;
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
            'lines' => ['required_without:pos_order_id', 'nullable', 'array', 'min:1', 'max:200'],
            ...$this->lineRules(),
            'cash_amount' => ['nullable', 'numeric', 'min:0', 'max:99999999'],
            'electronic_amount' => ['nullable', 'numeric', 'min:0', 'max:99999999'],
            'lottery_code' => ['nullable', 'string', 'max:20'],
            'customer_tax_id' => ['nullable', 'string', 'max:20'],
            'payment_terminal_transaction_id' => ['nullable', 'uuid', $this->existsInTenant('payment_terminal_transactions')],
        ];
    }
}
