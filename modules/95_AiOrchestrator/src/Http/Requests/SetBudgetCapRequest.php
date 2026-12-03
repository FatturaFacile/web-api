<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiOrchestrator\Application\Commands\SetTenantAiBudgetCapCommand;
use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;

/**
 * Monthly cap of the AI spend of the company; a null cap removes the limit.
 */
final class SetBudgetCapRequest extends FormRequest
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
        return [
            'monthly_token_budget_cap_amount' => ['present', 'nullable', 'numeric', 'min:0.01', 'max:999999999.99'],
            'budget_currency' => ['required', Rule::in(BudgetCurrency::values())],
            'degrade_to_local_on_budget_exceeded' => ['sometimes', 'boolean'],
        ];
    }

    public function toCommand(string $tenantId, ?string $userId): SetTenantAiBudgetCapCommand
    {
        $cap = $this->input('monthly_token_budget_cap_amount');

        return new SetTenantAiBudgetCapCommand(
            tenantId: $tenantId,
            userId: $userId,
            monthlyCap: $cap === null || $cap === '' ? null : number_format((float) $cap, 2, '.', ''),
            currency: BudgetCurrency::from((string) $this->input('budget_currency')),
            degradeToLocalOnBudgetExceeded: $this->boolean('degrade_to_local_on_budget_exceeded', true),
        );
    }
}
