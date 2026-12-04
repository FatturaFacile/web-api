<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class AssignThreadRequest extends FormRequest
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
            'user_id' => ['present', 'nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', app(TenantContext::class)->getTenantId())],
        ];
    }
}
