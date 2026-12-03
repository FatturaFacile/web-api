<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Infrastructure\Repositories;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\SwissEbill\Domain\Enums\EbillConnectionStatus;
use Modules\SwissEbill\Domain\Enums\EbillProtocol;
use Modules\SwissEbill\Domain\Enums\EbillProvider;
use Modules\SwissEbill\Domain\Repositories\EbillSettingRepositoryInterface;
use Modules\SwissEbill\Models\EbillSetting;
use Modules\SwissEbill\Models\EbillTransmission;

final class EloquentEbillSettingRepository implements EbillSettingRepositoryInterface
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    public function current(): ?EbillSetting
    {
        return EbillSetting::query()->orderByDesc('is_default')->orderBy('created_at')->first();
    }

    public function currentOrCreate(): EbillSetting
    {
        return $this->current() ?? $this->createIssuer([]);
    }

    public function all(): Collection
    {
        return EbillSetting::query()->orderByDesc('is_default')->orderBy('created_at')->get();
    }

    public function forIssuer(?string $issuerId): ?EbillSetting
    {
        return $issuerId === null || $issuerId === '' ? $this->current() : EbillSetting::query()->whereKey($issuerId)->first();
    }

    public function forTransmission(EbillTransmission $transmission): ?EbillSetting
    {
        $issuerId = $transmission->issuer_setting_id;

        return $issuerId === null ? $this->current() : (EbillSetting::query()->whereKey($issuerId)->first() ?? $this->current());
    }

    public function createIssuer(array $attributes): EbillSetting
    {
        $first = ! EbillSetting::query()->exists();

        return EbillSetting::query()->create($attributes + [
            'tenant_id' => $this->tenantContext->getTenantId(),
            'ebill_enabled' => false,
            'provider' => EbillProvider::SandboxSimulator->value,
            'channel_protocol' => EbillProtocol::RestJsonXml->value,
            'attach_courtesy_pdf' => true,
            'default_ebinterface_version' => 'SIX eBill XML',
            'connection_status' => EbillConnectionStatus::Untested->value,
            'is_default' => $first,
        ]);
    }

    public function makeDefault(EbillSetting $setting): EbillSetting
    {
        return DB::transaction(function () use ($setting): EbillSetting {
            EbillSetting::query()->whereKeyNot($setting->getKey())->where('is_default', true)->update(['is_default' => false]);
            $setting->forceFill(['is_default' => true])->save();

            return $setting;
        });
    }

    public function delete(EbillSetting $setting): void
    {
        $setting->delete();
    }

    public function hasTransmissions(EbillSetting $setting): bool
    {
        return EbillTransmission::query()->where('issuer_setting_id', $setting->getKey())->exists();
    }

    public function findByWebhookSlug(string $slug): ?EbillSetting
    {
        return EbillSetting::withoutGlobalScopes()->where('webhook_slug', $slug)->whereNull('deleted_at')->first();
    }

    public function save(EbillSetting $setting): EbillSetting
    {
        $setting->save();

        return $setting;
    }
}
