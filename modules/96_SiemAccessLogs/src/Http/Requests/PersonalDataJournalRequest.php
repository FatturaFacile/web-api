<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;

/**
 * Filters of the personal data access journal.
 */
final class PersonalDataJournalRequest extends FormRequest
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
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'entity_type' => ['nullable', 'string', 'max:120'],
            'actor_user_id' => ['nullable', 'uuid'],
            'action' => ['nullable', Rule::enum(DataAccessAction::class)],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
