<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\MasterData;

use Illuminate\Foundation\Http\FormRequest;

/**
 * An emergency contact of an employee (POST creates, PUT changes).
 */
final class SaveEmergencyContactRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'name' => [$required, 'string', 'max:160'],
            'relationship' => ['sometimes', 'nullable', 'string', 'max:80'],
            'phone' => [$required, 'string', 'max:40'],
            'alternate_phone' => ['sometimes', 'nullable', 'string', 'max:40'],
            'email' => ['sometimes', 'nullable', 'email', 'max:191'],
            'priority' => ['sometimes', 'integer', 'between:1,99'],
            'notes' => ['sometimes', 'nullable', 'string', 'max:1000'],
        ];
    }
}
