<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * The customer and the products the user chooses for what the automatic match of an NSO order could not decide.
 */
final class ResolveNsoOrderRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();
        $own = static fn (string $table) => Rule::exists($table, 'id')->where(static fn ($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'));

        return [
            'contact_id' => ['nullable', 'uuid', $own('contacts')],
            'lines' => ['nullable', 'array'],
            'lines.*' => ['required', 'uuid', $own('products')],
        ];
    }
}
