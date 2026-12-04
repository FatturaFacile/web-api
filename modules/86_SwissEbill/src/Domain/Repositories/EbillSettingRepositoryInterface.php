<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Domain\Repositories;

use Illuminate\Database\Eloquent\Collection;
use Modules\SwissEbill\Models\EbillSetting;
use Modules\SwissEbill\Models\EbillTransmission;

interface EbillSettingRepositoryInterface
{
    /**
     * The default issuer settings of the active company, null when none were saved yet.
     */
    public function current(): ?EbillSetting;

    /**
     * The default issuer settings of the active company; created with defaults (and a fresh webhook slug) when missing.
     */
    public function currentOrCreate(): EbillSetting;

    /**
     * Every issuer of the active company, the default issuer first.
     *
     * @return Collection<int, EbillSetting>
     */
    public function all(): Collection;

    /**
     * A given issuer of the active company, or the default issuer when no id is given. Null when the id is not an issuer of the company.
     */
    public function forIssuer(?string $issuerId): ?EbillSetting;

    /**
     * The issuer a transmission was (or is to be) sent with: its own issuer setting, the default issuer for transmissions made before multi-issuer.
     */
    public function forTransmission(EbillTransmission $transmission): ?EbillSetting;

    /**
     * Adds an issuer to the active company; the first one is the default issuer.
     *
     * @param  array<string, mixed>  $attributes
     */
    public function createIssuer(array $attributes): EbillSetting;

    /**
     * Makes an issuer the default one of the company (the others lose the flag).
     */
    public function makeDefault(EbillSetting $setting): EbillSetting;

    public function delete(EbillSetting $setting): void;

    /**
     * Whether any transmission was sent with the issuer.
     */
    public function hasTransmissions(EbillSetting $setting): bool;

    /**
     * The company that owns a webhook slug, looked up without a tenant context (the webhook is public).
     */
    public function findByWebhookSlug(string $slug): ?EbillSetting;

    public function save(EbillSetting $setting): EbillSetting;
}
