<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests\Concerns;

/**
 * The lines of a receipt: description, quantity, unit price net of VAT, VAT rate and, for a zero-rated line, the exemption nature.
 */
trait ReceiptLineRules
{
    /**
     * @return array<string, mixed>
     */
    protected function lineRules(string $key = 'lines'): array
    {
        return [
            $key.'.*.description' => ['required', 'string', 'max:255'],
            $key.'.*.quantity' => ['required', 'numeric', 'gt:0', 'max:999999'],
            $key.'.*.unit_price' => ['required', 'numeric', 'min:0', 'max:99999999'],
            $key.'.*.tax_rate' => ['required', 'numeric', 'between:0,100'],
            $key.'.*.vat_nature' => ['nullable', 'string', 'regex:/^N[1-6](\.[0-9])?$/i'],
        ];
    }
}
