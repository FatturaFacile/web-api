<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\FiscalPrinters\Http\Requests\Concerns\ReceiptLineRules;

/**
 * A void takes the whole receipt back and needs no lines; a return may name the lines it takes back, and takes them all when it names none.
 */
final class VoidOrReturnFiscalReceiptRequest extends FormRequest
{
    use ReceiptLineRules;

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
            'lines' => ['nullable', 'array', 'min:1', 'max:200'],
            ...$this->lineRules(),
            'reason' => ['nullable', 'string', 'max:255'],
        ];
    }
}
