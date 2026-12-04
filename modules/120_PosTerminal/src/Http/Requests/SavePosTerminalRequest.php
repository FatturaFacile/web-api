<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PosTerminal\Domain\Enums\Jurisdiction;

/**
 * Creation and update of a terminal: warehouse, price list, jurisdiction and the settings document (shortcuts, receipt layout, rounding).
 */
final class SavePosTerminalRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();
        $id = $this->route('id');
        $partial = $this->isMethod('PUT') || $this->isMethod('PATCH') ? 'sometimes' : 'required';

        return [
            'terminal_code' => [$partial, 'string', 'max:40', Rule::unique('pos_terminals', 'terminal_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($id) ? $id : null)],
            'name' => [$partial, 'string', 'max:160'],
            'warehouse_id' => [$partial, 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'legal_entity_id' => ['nullable', 'uuid', Rule::exists('companies', 'id')->where('tenant_id', $tenantId)],
            'default_price_list_id' => ['nullable', 'uuid', Rule::exists('price_lists', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'fiscal_device_id' => ['nullable', 'uuid'],
            'allow_offline_mode' => ['sometimes', 'boolean'],
            'jurisdiction' => ['sometimes', Rule::in(Jurisdiction::values())],
            'is_active' => ['sometimes', 'boolean'],
            'settings' => ['nullable', 'array'],
            'settings.shortcuts' => ['nullable', 'array'],
            'settings.shortcuts.*' => ['string', 'max:24'],
            'settings.receipt_layout' => ['nullable', 'array'],
            'settings.rounding' => ['nullable', 'array'],
            'settings.rounding.mode' => ['nullable', Rule::in(['none', 'chf_005'])],
            'settings.loyalty_point_value' => ['nullable', 'numeric', 'gt:0', 'max:1000'],
            'settings.cash_denominations' => ['nullable', 'array', 'max:40'],
            'settings.cash_denominations.*' => ['numeric', 'gt:0'],
        ];
    }
}
