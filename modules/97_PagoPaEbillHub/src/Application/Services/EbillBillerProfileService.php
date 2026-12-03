<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\EbillBillerProfile;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Domain\Support\BillerIdValidator;
use Modules\SwissEbill\Domain\Support\SwissUid;
use Modules\SwissEbill\Infrastructure\Gateways\EbillGatewayFactory;

/**
 * The Swiss eBill billers of the group: one profile per operating company (SA, Sagl) with its own biller id, network access and fallback rules.
 */
final class EbillBillerProfileService
{
    private const array FIELDS = [
        'company_id', 'biller_id', 'biller_name', 'uid_che', 'vat_number_che', 'network_partner', 'provider', 'api_base_url', 'client_id', 'client_secret',
        'signing_certificate_pem', 'private_key_pem', 'default_iban', 'default_qr_iban', 'standing_approval_enabled', 'fallback_channel', 'fallback_delay_hours',
        'attach_courtesy_pdf', 'webhook_secret', 'active',
    ];

    public function __construct(private readonly EbillGatewayFactory $gateways) {}

    /**
     * @param  array<string, mixed>  $filters  company_id, active
     * @return LengthAwarePaginator<int, EbillBillerProfile>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = EbillBillerProfile::query()->with('company')->orderBy('biller_name');

        if (! empty($filters['company_id'])) {
            $query->where('company_id', (string) $filters['company_id']);
        }

        if (isset($filters['active']) && $filters['active'] !== '') {
            $query->where('active', filter_var($filters['active'], FILTER_VALIDATE_BOOL));
        }

        return $query->paginate($perPage);
    }

    public function find(string $id): EbillBillerProfile
    {
        return EbillBillerProfile::query()->with('company')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws HubException biller_id_invalid, uid_invalid, biller_exists (409)
     */
    public function create(array $data, ?string $userId = null): EbillBillerProfile
    {
        $attributes = $this->attributes($data);

        if (EbillBillerProfile::query()->where('biller_id', $attributes['biller_id'])->exists()) {
            throw HubException::because('biller_exists', [], 409);
        }

        return EbillBillerProfile::query()->create($attributes + ['created_by' => $userId])->load('company');
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws HubException biller_id_invalid, uid_invalid, biller_exists (409)
     */
    public function update(string $id, array $data, ?string $userId = null): EbillBillerProfile
    {
        $profile = $this->find($id);
        $attributes = $this->attributes($data + $profile->only(['biller_id', 'uid_che']));

        if (isset($attributes['biller_id']) && EbillBillerProfile::query()->where('biller_id', $attributes['biller_id'])->whereKeyNot($profile->id)->exists()) {
            throw HubException::because('biller_exists', [], 409);
        }

        // A secret that is not in the request keeps its stored value: the API never echoes secrets, so the form cannot send them back.
        $profile->forceFill(array_filter($attributes, static fn (mixed $value, string $key): bool => ! in_array($key, ['client_secret', 'signing_certificate_pem', 'private_key_pem', 'webhook_secret'], true) || ($value !== null && $value !== ''), ARRAY_FILTER_USE_BOTH) + ['updated_by' => $userId])->save();

        return $profile->refresh()->load('company');
    }

    public function delete(string $id): void
    {
        $this->find($id)->delete();
    }

    /**
     * @return array{ok: bool, message: string, latency_ms: int|null}
     */
    public function testConnection(string $id): array
    {
        $profile = $this->find($id);
        $setting = $profile->toGatewaySetting();

        try {
            $result = $this->gateways->for($setting)->testConnection($setting);
        } catch (EbillException $e) {
            return ['ok' => false, 'message' => $e->errorCode(), 'latency_ms' => null];
        }

        return ['ok' => $result->isConnected(), 'message' => $result->message, 'latency_ms' => $result->latencyMs];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     *
     * @throws HubException
     */
    private function attributes(array $data): array
    {
        $attributes = array_intersect_key($data, array_flip(self::FIELDS));

        if (isset($attributes['biller_id'])) {
            $attributes['biller_id'] = BillerIdValidator::normalize((string) $attributes['biller_id']);

            if (! BillerIdValidator::isValid($attributes['biller_id'])) {
                throw HubException::because('biller_id_invalid');
            }
        }

        if (! empty($attributes['uid_che'])) {
            $uid = SwissUid::normalize((string) $attributes['uid_che']);

            if ($uid === null) {
                throw HubException::because('uid_invalid');
            }

            $attributes['uid_che'] = $uid;
        }

        if (! empty($attributes['signing_certificate_pem'])) {
            $attributes['certificate_expires_at'] = $this->expiry((string) $attributes['signing_certificate_pem']);
        }

        foreach (['default_iban', 'default_qr_iban'] as $field) {
            if (! empty($attributes[$field])) {
                $attributes[$field] = strtoupper((string) preg_replace('/\s+/', '', (string) $attributes[$field]));
            }
        }

        return $attributes;
    }

    private function expiry(string $pem): ?Carbon
    {
        $parsed = @openssl_x509_parse($pem);

        return is_array($parsed) && isset($parsed['validTo_time_t']) ? Carbon::createFromTimestamp((int) $parsed['validTo_time_t']) : null;
    }
}
