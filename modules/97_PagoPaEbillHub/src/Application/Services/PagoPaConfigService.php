<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PagoPaEbillHub\Domain\Enums\AuxDigit;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Infrastructure\Gateways\PagoPaGatewayFactory;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * The creditor institutions of the group: one configuration per company and station.
 */
final class PagoPaConfigService
{
    private const array FIELDS = [
        'company_id', 'creditor_fiscal_code', 'creditor_name', 'station_id', 'intermediary_id', 'application_code', 'aux_digit', 'segregation_code', 'cbill_code',
        'transport', 'provider', 'gpd_base_url', 'aca_base_url', 'fdr_base_url', 'api_key', 'mtls_certificate_pem', 'mtls_private_key_pem', 'app_io_service_id',
        'app_io_api_key', 'default_iban', 'secondary_iban', 'split_rules', 'webhook_secret', 'is_active',
    ];

    private const array SECRETS = ['api_key', 'mtls_certificate_pem', 'mtls_private_key_pem', 'app_io_api_key', 'webhook_secret'];

    public function __construct(private readonly PagoPaGatewayFactory $gateways) {}

    /**
     * @return LengthAwarePaginator<int, PagoPaIntermediaryConfig>
     */
    public function paginate(int $perPage): LengthAwarePaginator
    {
        return PagoPaIntermediaryConfig::query()->orderBy('creditor_name')->paginate($perPage);
    }

    public function find(string $id): PagoPaIntermediaryConfig
    {
        return PagoPaIntermediaryConfig::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId = null): PagoPaIntermediaryConfig
    {
        return PagoPaIntermediaryConfig::query()->create($this->attributes($data) + ['created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId = null): PagoPaIntermediaryConfig
    {
        $config = $this->find($id);
        $attributes = $this->attributes($data + ['aux_digit' => $config->aux_digit->value, 'segregation_code' => $config->segregation_code]);

        // A secret that is not in the request keeps its stored value: the API never echoes secrets, so the form cannot send them back.
        $attributes = array_filter($attributes, static fn (mixed $value, string $key): bool => ! in_array($key, self::SECRETS, true) || ($value !== null && $value !== ''), ARRAY_FILTER_USE_BOTH);
        $config->forceFill($attributes + ['updated_by' => $userId])->save();

        return $config->refresh();
    }

    /**
     * @throws HubException config_in_use (409)
     */
    public function delete(string $id): void
    {
        $config = $this->find($id);

        if (PagoPaDebtPosition::query()->where('config_id', $config->id)->exists()) {
            throw HubException::because('config_in_use', [], 409);
        }

        $config->delete();
    }

    /**
     * @return array{ok: bool, message: string, latency_ms: int|null}
     */
    public function testConnection(string $id): array
    {
        $config = $this->find($id);

        try {
            return $this->gateways->gateway($config)->testConnection($config);
        } catch (HubException $e) {
            return ['ok' => false, 'message' => $e->errorCode(), 'latency_ms' => null];
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     *
     * @throws HubException segregation_code_required
     */
    private function attributes(array $data): array
    {
        $attributes = array_intersect_key($data, array_flip(self::FIELDS));

        if (($data['aux_digit'] ?? null) === AuxDigit::Aux3->value && empty($data['segregation_code'])) {
            throw HubException::because('segregation_code_required');
        }

        foreach (['default_iban', 'secondary_iban'] as $field) {
            if (! empty($attributes[$field])) {
                $attributes[$field] = strtoupper((string) preg_replace('/\s+/', '', (string) $attributes[$field]));
            }
        }

        return $attributes;
    }
}
