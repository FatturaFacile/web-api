<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ArubaEInvoicing\Application\Services\ArubaConfigurationService;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaEnvironment;

final class UpdateArubaConfigurationRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'environment' => ['required', Rule::enum(ArubaEnvironment::class)],
            'username' => ['nullable', 'string', 'max:190'],
            'password' => ['nullable', 'string', 'max:190'],
            'codice_destinatario' => ['nullable', 'string', 'size:7', 'alpha_num'],
            'sender_vat_code' => ['nullable', 'string', 'max:20'],
            'sender_country_code' => ['nullable', 'string', 'size:2', 'alpha'],
            'auto_sign' => ['sometimes', 'boolean'],
            'enabled' => ['sometimes', 'boolean'],
            'tier' => ['sometimes', 'integer', 'between:0,'.(count((array) config('aruba_einvoicing.tiers')) - 1)],
            'activate_channel' => ['sometimes', 'boolean'],
        ];
    }

    /**
     * Without credentials stored a first save needs both.
     *
     * @return array<int, callable>
     */
    public function after(): array
    {
        return [function ($validator): void {
            $hasStored = app(ArubaConfigurationService::class)->current()?->hasCredentials() ?? false;

            if (! $hasStored && (blank($this->input('username')) || blank($this->input('password')))) {
                $validator->errors()->add('username', __('aruba.errors.credentials_missing'));
            }
        }];
    }
}
