<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ManufacturingCosting\Domain\Enums\LedgerEntryType;

/**
 * Manual WIP posting of an open production order: labor, machine or overhead time, or a by-product recovered. Material and subcontracting postings come
 * from the production documents of Mod 064 / Mod 065, never from here.
 */
final class PostLedgerEntryRequest extends FormRequest
{
    /** Entry types that can be posted by hand. */
    public const array ManualTypes = [LedgerEntryType::LaborTime, LedgerEntryType::MachineTime, LedgerEntryType::OverheadAbsorption, LedgerEntryType::ByProductRecovery];

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'entry_type' => ['required', Rule::in(array_map(static fn (LedgerEntryType $type): string => $type->value, self::ManualTypes))],
            'amount' => ['required', 'numeric', 'gt:0', 'max:1000000000'],
            'quantity' => ['nullable', 'numeric', 'min:0', 'max:1000000000', 'required_if:entry_type,by_product_recovery'],
            'minutes' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            'standard_rate' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'posting_date' => ['nullable', 'date'],
            'mfg_item_id' => ['nullable', 'uuid', 'required_if:entry_type,by_product_recovery', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)],
            'work_center_id' => ['nullable', 'uuid', Rule::exists('mfg_work_centers', 'id')->where('tenant_id', $tenantId)],
            'description' => ['nullable', 'string', 'max:240'],
        ];
    }
}
