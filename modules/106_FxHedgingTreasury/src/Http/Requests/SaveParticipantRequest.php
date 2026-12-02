<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Add or change a participant of a cash pool.
 */
final class SaveParticipantRequest extends FormRequest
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
            'subsidiary_company_id' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid'],
            'subsidiary_bank_account_id' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid'],
            'intercompany_current_account_id' => ['nullable', 'uuid'],
            'jurisdiction' => ['nullable', 'string', 'size:2', 'alpha'],
            'target_floor' => ['nullable', 'numeric'],
            'target_ceiling' => ['nullable', 'numeric'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
