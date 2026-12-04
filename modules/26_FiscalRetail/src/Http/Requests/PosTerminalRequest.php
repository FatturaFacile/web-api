<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FiscalRetail\Models\RetailSalePayment;

/**
 * Configuration of a till: where it sells from (branch, warehouse), at which prices (price list), with which payment
 * terminal and fiscal printer, and which payment methods it accepts.
 */
final class PosTerminalRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();
        $ownOrGlobal = static fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id');
        $current = $this->route('id');
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'terminal_code' => [$required, 'string', 'max:50', Rule::unique('pos_terminals', 'terminal_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($current)],
            'name' => [$required, 'string', 'max:255'],
            'channel' => ['nullable', Rule::in(['physical', 'web'])],
            'branch_name' => ['nullable', 'string', 'max:120'],
            'warehouse_id' => ['nullable', 'uuid', Rule::exists('warehouses', 'id')->where($ownOrGlobal)],
            'price_list_id' => ['nullable', 'uuid', Rule::exists('price_lists', 'id')->where($ownOrGlobal)],
            'hardware_serial' => ['nullable', 'string', 'max:100'],
            'rt_serial_number' => ['nullable', 'string', 'max:50'],
            'fiscal_printer_model' => ['nullable', 'string', 'max:80'],
            'payment_terminal_provider' => ['nullable', 'string', 'max:60'],
            'payment_methods' => ['nullable', 'array', 'max:12'],
            'payment_methods.*' => ['string', Rule::in(RetailSalePayment::Methods)],
            'offline_enabled' => ['nullable', 'boolean'],
            'receipt_prefix' => ['nullable', 'string', 'max:10', 'alpha_dash'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
