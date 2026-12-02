<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ConsignmentStock\Application\Commands\DeclareConsignmentConsumptionAndInvoiceCommand;

/** Consumption declared by the partner (direct quantities) or counted on the shelf (inventory by difference). */
final class DeclareConsumptionRequest extends FormRequest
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

        return [
            'mode' => ['required', Rule::in([DeclareConsignmentConsumptionAndInvoiceCommand::MODE_DIRECT, DeclareConsignmentConsumptionAndInvoiceCommand::MODE_SHELF_DIFFERENCE])],
            'period_date' => ['nullable', 'date'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'lines' => ['required', 'array', 'min:1'],
            'lines.*.product_id' => ['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)],
            'lines.*.consumed_qty' => ['required_if:mode,'.DeclareConsignmentConsumptionAndInvoiceCommand::MODE_DIRECT, 'nullable', 'numeric', 'gte:0'],
            'lines.*.counted_remaining_qty' => ['required_if:mode,'.DeclareConsignmentConsumptionAndInvoiceCommand::MODE_SHELF_DIFFERENCE, 'nullable', 'numeric', 'gte:0'],
        ];
    }
}
