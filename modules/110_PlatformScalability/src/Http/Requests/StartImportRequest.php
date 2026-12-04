<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Requests;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Illuminate\Foundation\Http\FormRequest;

/**
 * Starts a background CSV import. The user needs write access to the module that owns the imported records.
 */
final class StartImportRequest extends FormRequest
{
    /** Import target => module that guards it. */
    public const TARGETS = ['contacts' => 'crm', 'products' => 'inventory'];

    public function authorize(): bool
    {
        $module = self::TARGETS[(string) $this->input('target')] ?? null;
        $user = $this->user();

        return $module === null || ($user instanceof User && app(ModuleAccessGate::class)->allows($user, app(TenantContext::class)->getTenantId(), $module, 'write'));
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'target' => ['required', 'string', 'in:'.implode(',', array_keys(self::TARGETS))],
            'file' => ['required', 'file', 'mimes:csv,txt', 'max:'.(int) config('scalability.tasks.max_upload_kb', 51_200)],
        ];
    }
}
