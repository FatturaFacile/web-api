<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Move an asset (with its subtree) under another parent, or to the root. */
final class MoveAssetRequest extends FormRequest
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

        return [
            'parent_id' => ['present', 'nullable', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)],
        ];
    }
}
