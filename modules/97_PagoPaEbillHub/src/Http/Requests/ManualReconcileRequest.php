<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PagoPaEbillHub\Http\Requests\Concerns\HubRules;

/**
 * The manual override of the reconciliation: the bank credit the user says belongs to the flow (the flow comes from the path, or from the body for the board).
 */
final class ManualReconcileRequest extends FormRequest
{
    use HubRules;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'fdr_flow_id' => ['sometimes', 'uuid', $this->inTenant('pagopa_fdr_flows')],
            'bank_statement_line_id' => ['nullable', 'uuid', $this->inTenant('bank_statement_lines')],
        ];
    }
}
