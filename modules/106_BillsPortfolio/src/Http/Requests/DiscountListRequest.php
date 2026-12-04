<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BillsPortfolio\Domain\Enums\PortfolioListType;
use Modules\BillsPortfolio\Http\Requests\Concerns\PortfolioRules;

/**
 * A presentation list to the bank (also its simulation): the type, the bank account, the effects and the bank terms.
 */
final class DiscountListRequest extends FormRequest
{
    use PortfolioRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['list_type' => ['required', Rule::enum(PortfolioListType::class)]] + $this->listRules();
    }
}
