<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\FiscalPrinters\Http\Requests\Concerns\FiscalDeviceRules;

final class UpdateFiscalDeviceRequest extends FormRequest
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
        return $this->deviceRules('sometimes');
    }
}
