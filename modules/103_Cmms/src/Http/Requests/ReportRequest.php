<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Cmms\Domain\Enums\AssetLevel;

/** Period and scope of the reliability reports. */
final class ReportRequest extends FormRequest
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
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'asset_id' => ['nullable', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)],
            'asset_level' => ['nullable', Rule::in(AssetLevel::values())],
            'by' => ['nullable', Rule::in(['asset', 'cause'])],
        ];
    }
}
