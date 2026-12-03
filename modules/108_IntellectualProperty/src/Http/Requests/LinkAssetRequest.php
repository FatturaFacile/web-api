<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\IntellectualProperty\Http\Requests\Concerns\TenantRules;

/**
 * Link (or unlink with null) the intangible fixed asset of a filing.
 */
final class LinkAssetRequest extends FormRequest
{
    use TenantRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['intangible_asset_id' => ['present', 'nullable', 'uuid', $this->existsInTenant('eam_fixed_assets')]];
    }
}
