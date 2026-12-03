<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Illuminate\Support\Str;
use Modules\CorporateGroup\Models\Company;
use Modules\PagoPaEbillHub\Domain\Enums\EbillNetwork;
use Modules\PagoPaEbillHub\Domain\Enums\FallbackChannel;
use Modules\SwissEbill\Domain\Enums\EbillProtocol;
use Modules\SwissEbill\Domain\Enums\EbillProvider;
use Modules\SwissEbill\Models\EbillSetting;

/**
 * A Swiss eBill biller of one operating company (SA, Sagl) of the group: its biller id, the network access (SIX Paynet / PostFinance, credentials and
 * certificate encrypted at rest), the QR-IBAN used by the QR-bill and the fallback applied when the recipient does not take the eBill.
 *
 * @property string|null $company_id
 * @property string $biller_id
 * @property string $biller_name
 * @property string|null $uid_che
 * @property string|null $vat_number_che
 * @property EbillNetwork $network_partner
 * @property string $provider
 * @property string|null $api_base_url
 * @property string|null $client_id
 * @property string|null $client_secret
 * @property string|null $signing_certificate_pem
 * @property string|null $private_key_pem
 * @property Carbon|null $certificate_expires_at
 * @property string|null $default_iban
 * @property string|null $default_qr_iban
 * @property bool $standing_approval_enabled
 * @property FallbackChannel $fallback_channel
 * @property int $fallback_delay_hours
 * @property bool $attach_courtesy_pdf
 * @property bool $active
 */
final class EbillBillerProfile extends BaseEnterpriseModel
{
    protected $table = 'ebill_biller_profiles';

    /**
     * @var list<string>
     */
    protected $hidden = ['client_secret', 'signing_certificate_pem', 'private_key_pem', 'webhook_secret'];

    protected static function booted(): void
    {
        self::creating(static function (self $profile): void {
            if (empty($profile->webhook_slug)) {
                $profile->webhook_slug = Str::lower(Str::random(40));
            }
        });
    }

    public function webhookPath(): string
    {
        return '/api/v1/webhooks/ebill-hub/'.$this->webhook_slug;
    }

    protected function casts(): array
    {
        return [
            'webhook_secret' => 'encrypted',
            'network_partner' => EbillNetwork::class,
            'fallback_channel' => FallbackChannel::class,
            'client_secret' => 'encrypted',
            'signing_certificate_pem' => 'encrypted',
            'private_key_pem' => 'encrypted',
            'certificate_expires_at' => 'datetime',
            'standing_approval_enabled' => 'boolean',
            'fallback_delay_hours' => 'integer',
            'attach_courtesy_pdf' => 'boolean',
            'active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<Company, $this>
     */
    public function company(): BelongsTo
    {
        return $this->belongsTo(Company::class, 'company_id');
    }

    /**
     * The network access settings of the Mod 283 gateway built from this profile (never saved): the gateway, the payload builder and the preflight read
     * the biller of the company from it, so every operating company of the group transmits with its own biller id and certificate.
     */
    public function toGatewaySetting(): EbillSetting
    {
        $provider = EbillProvider::tryFrom($this->provider) ?? EbillProvider::SandboxSimulator;
        $setting = new EbillSetting;
        $setting->forceFill([
            'tenant_id' => $this->tenant_id,
            'ebill_enabled' => $this->active,
            'biller_id' => $this->biller_id,
            'provider' => $provider,
            'channel_protocol' => EbillProtocol::RestJsonXml,
            'api_base_url' => $this->api_base_url,
            'client_id' => $this->client_id,
            'client_secret' => $this->client_secret,
            'signing_certificate_pem' => $this->signing_certificate_pem,
            'private_key_pem' => $this->private_key_pem,
            'attach_courtesy_pdf' => $this->attach_courtesy_pdf,
            'default_ebinterface_version' => 'SIX eBill XML',
            'webhook_slug' => $this->webhook_slug,
            'webhook_secret' => $this->webhook_secret,
            'webhook_auth_mode' => 'hmac_sha256',
        ]);

        return $setting;
    }
}
