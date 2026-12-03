<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Str;
use Modules\PagoPaEbillHub\Domain\Enums\AuxDigit;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaProvider;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaTransport;

/**
 * The pagoPA creditor institution of one company: its fiscal code, station, intermediary, the identifiers that drive the IUV / notice number
 * generation, the technical partner endpoints and credentials (encrypted at rest), the App IO service and the split rules of the payments.
 *
 * @property string|null $company_id
 * @property string $creditor_fiscal_code
 * @property string $creditor_name
 * @property string $station_id
 * @property string $intermediary_id
 * @property string $application_code
 * @property AuxDigit $aux_digit
 * @property string|null $segregation_code
 * @property string|null $cbill_code
 * @property PagoPaTransport $transport
 * @property PagoPaProvider $provider
 * @property string|null $gpd_base_url
 * @property string|null $aca_base_url
 * @property string|null $fdr_base_url
 * @property string|null $api_key
 * @property string|null $mtls_certificate_pem
 * @property string|null $mtls_private_key_pem
 * @property string|null $app_io_service_id
 * @property string|null $app_io_api_key
 * @property string|null $default_iban
 * @property string|null $secondary_iban
 * @property list<array<string, mixed>>|null $split_rules
 * @property string $webhook_slug
 * @property string|null $webhook_secret
 * @property bool $is_active
 */
final class PagoPaIntermediaryConfig extends BaseEnterpriseModel
{
    protected $table = 'pagopa_intermediary_configs';

    /**
     * Secrets never leave the API in a response or in a log.
     *
     * @var list<string>
     */
    protected $hidden = ['api_key', 'mtls_certificate_pem', 'mtls_private_key_pem', 'app_io_api_key', 'webhook_secret'];

    protected static function booted(): void
    {
        self::creating(static function (self $config): void {
            if (empty($config->webhook_slug)) {
                $config->webhook_slug = Str::lower(Str::random(40));
            }
        });
    }

    protected function casts(): array
    {
        return [
            'aux_digit' => AuxDigit::class,
            'transport' => PagoPaTransport::class,
            'provider' => PagoPaProvider::class,
            'api_key' => 'encrypted',
            'mtls_certificate_pem' => 'encrypted',
            'mtls_private_key_pem' => 'encrypted',
            'app_io_api_key' => 'encrypted',
            'webhook_secret' => 'encrypted',
            'split_rules' => 'array',
            'is_active' => 'boolean',
        ];
    }

    public function webhookPath(): string
    {
        return '/api/v1/webhooks/pagopa/'.$this->webhook_slug;
    }

    /**
     * @return HasMany<PagoPaDebtPosition, $this>
     */
    public function debtPositions(): HasMany
    {
        return $this->hasMany(PagoPaDebtPosition::class, 'config_id');
    }
}
