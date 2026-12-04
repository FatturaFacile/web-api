<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\Inventory\Enums\ShelfLifeEnforcementMode;
use Modules\Inventory\Enums\ShelfLifeReferenceDate;
use Modules\Inventory\Enums\ShelfLifeSalesChannel;
use Modules\Inventory\Http\Requests\Concerns\ValidatesTenantRecords;

/**
 * Creates or updates a customer / channel minimum residual shelf-life agreement. A rule needs a customer or a sales
 * channel as its scope and at least a minimum of days or of percent.
 */
final class StoreCustomerShelfLifeRuleRequest extends FormRequest
{
    use ValidatesTenantRecords;

    public function authorize(): bool
    {
        return Gate::allows('inventory.manage');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $presence = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'customer_id' => ['nullable', 'uuid', $this->tenantExists('contacts'), 'required_without:sales_channel'],
            'sales_channel' => ['nullable', Rule::enum(ShelfLifeSalesChannel::class), 'required_without:customer_id'],
            'stock_item_id' => ['nullable', 'uuid', $this->tenantExists('stock_items')],
            'stock_item_category_id' => ['nullable', 'uuid', $this->tenantExists('stock_item_categories')],
            'min_residual_days' => ['nullable', 'integer', 'min:0', 'max:36500', 'required_without:min_residual_percent'],
            'min_residual_percent' => ['nullable', 'numeric', 'between:0,100', 'required_without:min_residual_days'],
            'enforcement_mode' => [$presence, Rule::enum(ShelfLifeEnforcementMode::class)],
            'reference_date_type' => [$presence, Rule::enum(ShelfLifeReferenceDate::class)],
            'priority' => ['nullable', 'integer', 'between:-1000,1000'],
            'is_active' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
