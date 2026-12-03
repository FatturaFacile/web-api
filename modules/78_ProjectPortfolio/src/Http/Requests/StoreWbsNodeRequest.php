<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\ProjectPortfolio\Http\Requests\Concerns\WbsNodeRules;

final class StoreWbsNodeRequest extends FormRequest
{
    use WbsNodeRules;

    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return $this->wbsNodeRules(partial: false);
    }
}
