<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Application\Commands;

use Illuminate\Support\Str;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Domain\Repositories\EbillSettingRepositoryInterface;

/**
 * Issues a new webhook secret. The plain value is returned once, to be pasted into the SIX Paynet / PostFinance portal.
 */
final class RotateEbillWebhookSecretHandler
{
    public function __construct(private readonly EbillSettingRepositoryInterface $settings) {}

    public function handle(?string $userId = null, ?string $issuerId = null): string
    {
        $setting = $issuerId === null ? $this->settings->currentOrCreate() : ($this->settings->forIssuer($issuerId) ?? throw new EbillException('issuer_not_found', 'The eBill issuer does not exist.', 404));
        $secret = Str::random(48);
        $setting->forceFill(['webhook_secret' => $secret, 'updated_by' => $userId]);
        $this->settings->save($setting);

        return $secret;
    }
}
