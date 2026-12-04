<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Models\DockAppointment;

final class CallToDockRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('operate', DockAppointment::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'dock_id' => ['nullable', 'uuid', Rule::exists('loading_docks', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())],
            'channels' => ['nullable', 'array', 'max:3'],
            'channels.*' => ['string', Rule::in(['sms', 'whatsapp', 'display'])],
        ];
    }
}
