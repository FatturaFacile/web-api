<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiBranch\Domain\Enums\BranchType;

/** Create or change a branch / local unit. The registry rules of the jurisdiction (REA, BUR-REE, ZEFIX) are checked by the compliance strategy. */
final class SaveBranchRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();
        $id = $this->route('id');

        return [
            'branch_code' => [$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('company_branch_locations', 'branch_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($id)],
            'name' => [$required, 'string', 'max:200'],
            'branch_type' => [$required, Rule::in(BranchType::values())],
            'bur_ree_establishment_id' => ['nullable', 'string', 'max:30'],
            'zefix_branch_uid' => ['nullable', 'string', 'max:30'],
            'canton_code' => ['nullable', 'string', 'size:2'],
            'default_language' => ['sometimes', Rule::in(['it', 'de', 'fr', 'en'])],
            'qr_iban' => ['nullable', 'string', 'max:40'],
            'bank_account_id' => ['nullable', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)],
            'rea_office_province' => ['nullable', 'string', 'size:2'],
            'rea_local_unit_number' => ['nullable', 'string', 'max:20'],
            'separate_vat_activity_art36_id' => ['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)],
            'default_warehouse_id' => ['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)],
            'default_bank_account_id' => ['nullable', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)],
            'default_geo_price_list_id' => ['nullable', 'uuid', Rule::exists('geographic_regional_price_lists', 'id')->where('tenant_id', $tenantId)],
            'address_street' => ['nullable', 'string', 'max:200'],
            'address_city' => ['nullable', 'string', 'max:120'],
            'address_postal_code' => ['nullable', 'string', 'max:12'],
            'address_country' => ['sometimes', Rule::in(['CH', 'IT', 'LI'])],
            'letterhead_header_html' => ['nullable', 'string', 'max:20000'],
            'letterhead_footer_html' => ['nullable', 'string', 'max:20000'],
            'logo_media_id' => ['nullable', 'uuid'],
            'is_active' => ['sometimes', 'boolean'],
            'is_headquarters' => ['sometimes', 'boolean'],
        ];
    }
}
