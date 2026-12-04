<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\FiscalPrinters\Http\Requests\Concerns\FiscalDeviceRules;

final class StoreFiscalDeviceRequest extends FormRequest
{
    use FiscalDeviceRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->deviceRules('required');
    }
}
