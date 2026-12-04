<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;

/**
 * The result a terminal gateway pushes. The request is authenticated by the signature header, checked by the handler against the raw body.
 */
final class PaymentTerminalCallbackRequest extends FormRequest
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
        return [
            'status' => ['required', 'string', Rule::in(array_map(static fn (TerminalTransactionStatus $status): string => $status->value, TerminalTransactionStatus::cases()))],
            'terminal_reference_id' => ['nullable', 'string', 'max:100'],
            'authorization_code' => ['nullable', 'string', 'max:40'],
            'masked_pan' => ['nullable', 'string', 'max:25'],
            'card_brand' => ['nullable', 'string', 'max:30'],
        ];
    }
}
