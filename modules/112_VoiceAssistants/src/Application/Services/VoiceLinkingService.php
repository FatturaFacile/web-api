<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\VoiceAssistants\Domain\Enums\VoiceIntent;
use Modules\VoiceAssistants\Domain\Enums\VoiceLocale;
use Modules\VoiceAssistants\Domain\Enums\VoicePlatform;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * Creates, updates and revokes the links between a user and a voice surface, and resolves the link of a caller (an OAuth token of a smart speaker, or a
 * signed in user of the apps and of the browser console).
 */
final class VoiceLinkingService
{
    public const string TOKEN_PREFIX = 'vat_';

    public function __construct(private readonly VoiceAuditService $audit, private readonly TenantContext $tenants) {}

    /**
     * The link of a person on one surface. The same user on the same surface and device keeps a single link, so a second authorisation renews it.
     *
     * @param  array{display_name?: ?string, oauth_client_id?: ?string, external_account_id?: ?string, device_fingerprint?: ?string, allowed_voice_intents?: list<string>|null}  $attributes
     */
    public function link(User $user, string $tenantId, VoicePlatform $platform, VoiceLocale $locale, array $attributes = []): VoiceAssistantAccountLinking
    {
        $device = $attributes['device_fingerprint'] ?? $attributes['external_account_id'] ?? null;

        $query = VoiceAssistantAccountLinking::query()
            ->where('user_id', $user->id)
            ->where('voice_platform', $platform->value);

        if ($device !== null) {
            $query->where(function ($inner) use ($device): void {
                $inner->where('device_fingerprint', $device)->orWhere('external_account_id', $device);
            });
        }

        $linking = $query->orderByDesc('created_at')->first();
        $created = $linking === null;

        if ($linking === null) {
            $linking = new VoiceAssistantAccountLinking;
            $linking->forceFill(['tenant_id' => $tenantId, 'user_id' => $user->id, 'voice_platform' => $platform->value, 'created_by' => $user->id]);
        }

        $linking->forceFill([
            'locale' => $locale->value,
            'is_active' => true,
            'revoked_at' => null,
            'display_name' => $attributes['display_name'] ?? $linking->display_name,
            'oauth_client_id' => $attributes['oauth_client_id'] ?? $linking->oauth_client_id,
            'external_account_id' => $attributes['external_account_id'] ?? $linking->external_account_id,
            'device_fingerprint' => $attributes['device_fingerprint'] ?? $linking->device_fingerprint,
            'allowed_voice_intents_json' => $this->sanitiseIntents($attributes['allowed_voice_intents'] ?? $linking->allowed_voice_intents_json),
            'updated_by' => $user->id,
        ])->save();

        $this->audit->linkingEvent(VoiceAuditService::ACCOUNT_LINKED, $linking, ['created' => $created]);

        return $linking;
    }

    /**
     * The link used by the apps and the browser console: created on first use, without a PIN until the user sets one.
     */
    public function inAppLinking(User $user, string $tenantId, VoicePlatform $platform, VoiceLocale $locale, ?string $device = null): VoiceAssistantAccountLinking
    {
        $existing = VoiceAssistantAccountLinking::query()
            ->where('user_id', $user->id)
            ->where('voice_platform', $platform->value)
            ->where('is_active', true)
            ->when($device !== null, fn ($query) => $query->where('device_fingerprint', $device))
            ->orderByDesc('created_at')
            ->first();

        return $existing ?? $this->link($user, $tenantId, $platform, $locale, ['device_fingerprint' => $device ?? 'default', 'display_name' => null]);
    }

    /**
     * @param  list<string>  $intents
     */
    public function updateSettings(VoiceAssistantAccountLinking $linking, ?array $intents, ?VoiceLocale $locale, ?string $displayName, string $actorId): VoiceAssistantAccountLinking
    {
        $before = $linking->effectiveIntents();

        $linking->forceFill(array_filter([
            'allowed_voice_intents_json' => $intents === null ? null : $this->sanitiseIntents($intents),
            'locale' => $locale?->value,
            'display_name' => $displayName,
            'updated_by' => $actorId,
        ], static fn (mixed $value): bool => $value !== null));
        $linking->save();

        if ($intents !== null) {
            $this->audit->linkingEvent(VoiceAuditService::PERMISSIONS_CHANGED, $linking, ['before' => $before, 'after' => $linking->effectiveIntents()]);
        }

        return $linking;
    }

    /**
     * Unlinks a surface: the tokens stop working at once and the PIN window closes.
     */
    public function revoke(VoiceAssistantAccountLinking $linking, string $actorId): VoiceAssistantAccountLinking
    {
        $linking->forceFill([
            'is_active' => false,
            'revoked_at' => now(),
            'access_token_hash' => null,
            'access_token_expires_at' => null,
            'refresh_token_hash' => null,
            'refresh_token_expires_at' => null,
            'voice_pin_verified_until' => null,
            'updated_by' => $actorId,
        ])->save();

        $this->audit->linkingEvent(VoiceAuditService::ACCOUNT_REVOKED, $linking);

        return $linking;
    }

    /**
     * Opens a pairing: a short code and a deep link that the phone app (Siri Shortcuts, App Actions) redeems once to tell the server which device it is.
     *
     * @return array{code: string, deep_link: string, expires_at: string}
     */
    public function createPairing(User $user, string $tenantId, VoicePlatform $platform, VoiceLocale $locale): array
    {
        $code = strtoupper(Str::random(8));
        $expires = now()->addMinutes(10);

        Cache::put($this->pairingKey($code), ['user_id' => $user->id, 'tenant_id' => $tenantId, 'platform' => $platform->value, 'locale' => $locale->value], $expires);

        return [
            'code' => $code,
            'deep_link' => 'fatturafacile://voice/pair?code='.$code.'&platform='.$platform->value,
            'expires_at' => $expires->toIso8601String(),
        ];
    }

    /**
     * Redeems a pairing code (single use) and links the device.
     */
    public function redeemPairing(string $code, string $deviceFingerprint, ?string $displayName): ?VoiceAssistantAccountLinking
    {
        $payload = Cache::pull($this->pairingKey(strtoupper(trim($code))));

        if (! is_array($payload)) {
            return null;
        }

        $user = User::query()->find($payload['user_id']);
        $tenant = Tenant::query()->find($payload['tenant_id']);

        if (! $user instanceof User || ! $user->is_active || ! $tenant instanceof Tenant) {
            return null;
        }

        return $this->tenants->runWithTenant($tenant, fn (): VoiceAssistantAccountLinking => $this->link(
            $user,
            (string) $tenant->id,
            VoicePlatform::from((string) $payload['platform']),
            VoiceLocale::from((string) $payload['locale']),
            ['device_fingerprint' => $deviceFingerprint, 'display_name' => $displayName],
        ));
    }

    /**
     * The link behind an OAuth access token of a smart speaker. Tokens are opaque and live only on voice endpoints; a revoked or expired one resolves to null.
     */
    public function resolveAccessToken(?string $plain): ?VoiceAssistantAccountLinking
    {
        if ($plain === null || ! str_starts_with($plain, self::TOKEN_PREFIX)) {
            return null;
        }

        $linking = VoiceAssistantAccountLinking::query()
            ->withoutGlobalScope(TenantScope::class)
            ->where('access_token_hash', hash('sha256', $plain))
            ->where('is_active', true)
            ->first();

        if ($linking === null || ($linking->access_token_expires_at !== null && $linking->access_token_expires_at->isPast())) {
            return null;
        }

        return $linking;
    }

    public function touch(VoiceAssistantAccountLinking $linking): void
    {
        $linking->forceFill(['last_used_at' => now()])->saveQuietly();
    }

    /**
     * @param  list<string>|null  $intents
     * @return list<string>|null
     */
    private function sanitiseIntents(?array $intents): ?array
    {
        if ($intents === null) {
            return null;
        }

        $known = array_map(static fn (VoiceIntent $intent): string => $intent->value, VoiceIntent::configurable());
        $unknown = array_values(array_diff($intents, $known));

        if ($unknown !== []) {
            throw ValidationException::withMessages(['allowed_voice_intents' => __('voice_assistant.errors.unknown_intent', ['intent' => $unknown[0]])]);
        }

        return array_values(array_unique($intents));
    }

    private function pairingKey(string $code): string
    {
        return 'voice:pairing:'.hash('sha256', $code);
    }
}
