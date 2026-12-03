<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IntellectualProperty\Domain\Enums\IpStatus;
use Modules\IntellectualProperty\Domain\Enums\JurisdictionOffice;
use Modules\IntellectualProperty\Domain\Enums\OppositionStatus;
use Modules\IntellectualProperty\Domain\Enums\TrademarkMarkType;
use Modules\IntellectualProperty\Http\Requests\Concerns\TenantRules;

/**
 * Create or change a national / regional filing of a family. The statutory deadlines are calculated, not entered.
 */
final class SaveFilingRequest extends FormRequest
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
        $unique = $this->uniqueInTenant('ip_national_filings', 'application_number')->ignore($this->route('id'));

        if ($this->filled('jurisdiction_office')) {
            $unique->where('jurisdiction_office', (string) $this->input('jurisdiction_office'));
        }

        return [
            'jurisdiction_office' => ['required', Rule::enum(JurisdictionOffice::class)],
            'country_code' => ['required', 'string', 'min:2', 'max:3'],
            'application_number' => ['required', 'string', 'max:80', $unique],
            'filing_date' => ['required', 'date'],
            'publication_number' => ['nullable', 'string', 'max:80'],
            'publication_date' => ['nullable', 'date', 'after_or_equal:filing_date'],
            'registration_grant_number' => ['nullable', 'string', 'max:80'],
            'registration_grant_date' => ['nullable', 'date', 'after_or_equal:filing_date'],
            'expiration_date' => ['nullable', 'date', 'after:filing_date'],
            'nice_class_numbers' => ['nullable', 'array', 'max:45'],
            'nice_class_numbers.*' => ['integer', 'min:1', 'max:45', 'distinct'],
            'trademark_mark_type' => ['nullable', Rule::enum(TrademarkMarkType::class)],
            'watch_service_active' => ['nullable', 'boolean'],
            'opposition_deadline' => ['nullable', 'date'],
            'opposition_status' => ['nullable', Rule::enum(OppositionStatus::class)],
            'patent_attorney_contact_id' => ['nullable', 'uuid', $this->existsInTenant('contacts')],
            'intangible_asset_id' => ['nullable', 'uuid', $this->existsInTenant('eam_fixed_assets')],
            'status' => ['nullable', Rule::enum(IpStatus::class)],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
