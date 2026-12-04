<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRuleType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\Jurisdiction;
use Modules\OutpatientSurgeryClinic\Domain\Enums\PayerType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\RoomType;
use Modules\OutpatientSurgeryClinic\Domain\Enums\StaffRole;

/**
 * Create or change a master data record of the clinic; the rules follow the entity of the route (rooms, staff, kits, fee rules, payer conventions,
 * implant stock lots). Unique codes are unique inside the active company.
 */
final class SaveMasterDataRequest extends FormRequest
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
        $ignore = $this->route('id');

        $unique = static fn (string $table, string $column) => Rule::unique($table, $column)
            ->where(static fn ($query) => $query->where('tenant_id', $tenantId)->whereNull('deleted_at'))
            ->ignore($ignore);

        return match ((string) $this->route('entity')) {
            'rooms' => [
                'code' => [$required, 'string', 'max:30', $unique('operating_rooms', 'code')],
                'name' => [$required, 'string', 'max:120'],
                'room_type' => [$required, Rule::enum(RoomType::class)],
                'capabilities' => ['nullable', 'array', 'max:30'],
                'capabilities.*' => ['string', 'max:60'],
                'turnover_minutes' => ['nullable', 'integer', 'min:0', 'max:240'],
                'sanitization_minutes' => ['nullable', 'integer', 'min:0', 'max:240'],
                'is_active' => ['nullable', 'boolean'],
            ],
            'staff' => [
                'user_id' => ['nullable', 'uuid'],
                'name' => [$required, 'string', 'max:160'],
                'role' => [$required, Rule::enum(StaffRole::class)],
                'license_number' => ['nullable', 'string', 'max:60'],
                'email' => ['nullable', 'email', 'max:160'],
                'is_active' => ['nullable', 'boolean'],
            ],
            'kits' => [
                'code' => [$required, 'string', 'max:40', $unique('sterile_instrument_kits', 'code')],
                'name' => [$required, 'string', 'max:160'],
                'instrument_count' => ['nullable', 'integer', 'min:0', 'max:2000'],
            ],
            'fee-rules' => [
                'role' => [$required, Rule::enum(FeeRole::class)->except([FeeRole::CLINIC])],
                'tariff_code' => ['nullable', 'string', 'max:40'],
                'rule_type' => [$required, Rule::enum(FeeRuleType::class)],
                'rule_value' => [$required, 'numeric', 'min:0', 'max:10000000'],
                'deduct_room_rental' => ['nullable', 'boolean'],
                'deduct_materials' => ['nullable', 'boolean'],
                'is_active' => ['nullable', 'boolean'],
            ],
            'payer-conventions' => [
                'code' => [$required, 'string', 'max:30', $unique('clinic_payer_conventions', 'code')],
                'name' => [$required, 'string', 'max:120'],
                'payer_type' => [$required, Rule::enum(PayerType::class)],
                'jurisdiction' => [$required, Rule::enum(Jurisdiction::class)],
                'coverage_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
                'deductible_amount' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
                'copay_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
                'ceiling_amount' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
                'is_active' => ['nullable', 'boolean'],
            ],
            'stock-lots' => [
                'gtin' => [$required, 'digits:14'],
                'lot_number' => [$required, 'string', 'max:40'],
                'serial_number' => ['nullable', 'string', 'max:40'],
                'expiry_date' => ['nullable', 'date'],
                'device_name' => [$required, 'string', 'max:200'],
                'manufacturer' => [$required, 'string', 'max:160'],
                'supplier' => ['nullable', 'string', 'max:160'],
                'is_consignment' => ['nullable', 'boolean'],
                'quantity_on_hand' => ['nullable', 'integer', 'min:0', 'max:100000'],
                'unit_cost' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            ],
            default => [],
        };
    }
}
