<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Render a reply template against a certified message.
 */
final class RenderTemplateRequest extends FormRequest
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
        return ['message_id' => ['required', 'uuid', Rule::exists('certified_messages', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())]];
    }
}
