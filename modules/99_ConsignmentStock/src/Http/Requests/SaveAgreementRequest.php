<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Enums\AgreementType;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\FiscalJurisdiction;

/** Create or change a consignment / approval agreement. */
final class SaveAgreementRequest extends FormRequest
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

        return [
            'partner_id' => [$required, 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)],
            'direction' => [$required, Rule::in(Direction::values())],
            'agreement_type' => [$required, Rule::in(AgreementType::values())],
            'fiscal_jurisdiction' => ['nullable', Rule::in(FiscalJurisdiction::values())],
            'statutory_max_days_limit' => ['sometimes', 'integer', 'min:1', 'max:1825'],
            'auto_invoice_on_expiry' => ['sometimes', 'boolean'],
            'min_stock_threshold' => ['nullable', 'numeric', 'min:0'],
            'max_stock_threshold' => ['nullable', 'numeric', 'min:0'],
            'status' => [$this->isMethod('POST') ? 'prohibited' : 'sometimes', Rule::in(AgreementStatus::values())],
        ];
    }
}
