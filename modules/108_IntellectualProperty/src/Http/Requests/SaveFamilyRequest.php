<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IntellectualProperty\Domain\Enums\IpStatus;
use Modules\IntellectualProperty\Domain\Enums\IpType;
use Modules\IntellectualProperty\Http\Requests\Concerns\TenantRules;

/**
 * Create or change an IP family (patent family, trademark, design, domain, know-how, software copyright).
 */
final class SaveFamilyRequest extends FormRequest
{
    use TenantRules;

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
            'code' => ['nullable', 'string', 'max:40', $this->uniqueInTenant('ip_families', 'code')->ignore($this->route('id'))],
            'title' => ['required', 'string', 'max:255'],
            'abstract' => ['nullable', 'string', 'max:10000'],
            'ip_type' => ['required', Rule::enum(IpType::class)],
            'status' => ['nullable', Rule::enum(IpStatus::class)],
            'earliest_priority_date' => ['nullable', 'date'],
            'priority_country_code' => ['nullable', 'string', 'min:2', 'max:3'],
            'priority_application_number' => ['nullable', 'string', 'max:60'],
            'rd_project_id' => ['nullable', 'uuid', $this->existsInTenant('projects')],
            'metadata' => ['nullable', 'array'],
        ];
    }
}
