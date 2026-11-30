<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ConversationalPortalAiBot\Application\Services\CardActionService;

/**
 * Action on an invoice card: PDF link or payment start.
 */
final class InvoiceCardRequest extends FormRequest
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
            'invoice_id' => ['required', 'uuid'],
            'payment_method' => ['nullable', 'string', Rule::in(CardActionService::METHODS)],
        ];
    }
}
