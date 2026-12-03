<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollaborationWorkspace\Domain\Enums\OAuthPurpose;

/**
 * The start of an OAuth2 consent (purpose workspace: an administrator connects the company workspace; identity: a user links the personal account).
 * Connecting a workspace is reserved to the administrators of the company.
 */
final class OAuthRequest extends FormRequest
{
    public function authorize(): bool
    {
        $purpose = OAuthPurpose::tryFrom((string) $this->input('purpose', OAuthPurpose::Workspace->value)) ?? OAuthPurpose::Workspace;

        if ($purpose === OAuthPurpose::Identity) {
            return true;
        }

        return app(ModuleAccessGate::class)->allows($this->user(), app(TenantContext::class)->getTenantId(), 'collaboration_workspace', 'write');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'purpose' => ['sometimes', 'string', Rule::in(array_map(static fn (OAuthPurpose $purpose): string => $purpose->value, OAuthPurpose::cases()))],
            'code' => [Rule::requiredIf(fn (): bool => $this->routeIs('collaboration.workspace.oauth.callback')), 'string', 'max:4096'],
            'state' => [Rule::requiredIf(fn (): bool => $this->routeIs('collaboration.workspace.oauth.callback')), 'string', 'max:255'],
        ];
    }

    public function purpose(): OAuthPurpose
    {
        return OAuthPurpose::tryFrom((string) $this->input('purpose', OAuthPurpose::Workspace->value)) ?? OAuthPurpose::Workspace;
    }
}
