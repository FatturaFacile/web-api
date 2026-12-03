<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ManufacturingCosting\Application\Handlers\GetProductionVarianceAnalysisReportHandler;
use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;

/**
 * Filters of the production variance analysis, the WIP valuation schedule and their export.
 */
final class CostingReportRequest extends FormRequest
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
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'department_code' => ['nullable', 'string', 'max:40'],
            'work_center_id' => ['nullable', 'uuid', Rule::exists('mfg_work_centers', 'id')->where('tenant_id', $tenantId)],
            'item_id' => ['nullable', 'uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)],
            'category' => ['nullable', Rule::in(array_keys(GetProductionVarianceAnalysisReportHandler::Categories))],
            'standard' => ['nullable', Rule::enum(ValuationStandard::class)],
            'fiscal_year' => ['nullable', 'integer', 'min:2000', 'max:2100'],
            'dataset' => ['nullable', Rule::in(['variance', 'wip'])],
            'format' => ['nullable', Rule::in(['csv', 'xlsx', 'pdf', 'json'])],
        ];
    }
}
