<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class ExecuteDailyFiscalZClosureRequest extends FormRequest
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
        return ['closure_date' => ['nullable', 'date_format:Y-m-d']];
    }
}
