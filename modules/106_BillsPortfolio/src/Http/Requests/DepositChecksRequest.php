<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\BillsPortfolio\Http\Requests\Concerns\PortfolioRules;

/**
 * Deposit of cheques in a company bank account (the value date is the deposit date plus the bank value days).
 */
final class DepositChecksRequest extends FormRequest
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
        return $this->listRules();
    }
}
