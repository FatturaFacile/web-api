<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use Illuminate\Support\Collection;
use Modules\CertifiedMailNlpGateway\Application\Dto\ConnectionTestResult;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ConnectionStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Throwable;

/**
 * Configuration of the certified mailboxes: PEC / REM accounts with the provider presets (IMAP/S + SMTP/S) and the Swiss IncaMail / PrivaSphere accounts (API
 * or mail gateway, compliance flags, organization certificate). Credentials are stored encrypted and never returned; an update that leaves a secret out keeps it.
 */
final class AccountService
{
    /**
     * @var list<string>
     */
    private const array SECRETS = ['password', 'api_key', 'organization_certificate'];

    public function __construct(private readonly ConnectorRegistry $connectors) {}

    /**
     * @return Collection<int, CertifiedMailAccount>
     */
    public function list(): Collection
    {
        return CertifiedMailAccount::query()->orderBy('name')->get();
    }

    public function find(string $id): CertifiedMailAccount
    {
        return CertifiedMailAccount::query()->find($id) ?? throw CertifiedMailException::notFound('account_not_found');
    }

    /**
     * @return array<string, array<string, mixed>>
     */
    public function presets(): array
    {
        return (array) config('certified_mail.presets', []);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): CertifiedMailAccount
    {
        $account = new CertifiedMailAccount($this->prepare($data));
        $account->created_by = $userId;
        $account->save();

        return $account->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): CertifiedMailAccount
    {
        $account = $this->find($id);

        foreach (self::SECRETS as $secret) {
            if (! isset($data[$secret]) || $data[$secret] === '') {
                unset($data[$secret]);
            }
        }

        $account->fill($this->prepare($data, $account));
        $account->updated_by = $userId;
        $account->save();

        return $account->refresh();
    }

    public function delete(string $id): void
    {
        $this->find($id)->delete();
    }

    public function test(string $id): ConnectionTestResult
    {
        $account = $this->find($id);

        try {
            $result = $this->connectors->for($account->provider_type)->test($account);
            $account->forceFill(['connection_status' => ConnectionStatus::Ok, 'last_error' => null])->save();

            return $result;
        } catch (CertifiedMailException $exception) {
            $key = $exception->getMessage();
        } catch (Throwable $exception) {
            report($exception);
            $key = 'connection_unreachable';
        }

        $account->forceFill(['connection_status' => ConnectionStatus::Failed, 'last_error' => $key])->save();

        return new ConnectionTestResult(false, $key);
    }

    /**
     * Fills the preset defaults, derives the jurisdiction and the subject of the organization certificate.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function prepare(array $data, ?CertifiedMailAccount $current = null): array
    {
        $presetCode = (string) ($data['preset'] ?? ($current === null ? 'custom' : $current->preset));
        $preset = $this->presets()[$presetCode] ?? [];
        $type = ProviderType::tryFrom((string) ($data['provider_type'] ?? $preset['provider_type'] ?? ($current === null ? '' : $current->provider_type->value)));

        if ($type === null) {
            throw CertifiedMailException::invalid('provider_unknown');
        }

        $data['provider_type'] = $type->value;
        $data['jurisdiction'] = $type->jurisdiction()->value;

        if ($current === null || isset($data['preset'])) {
            foreach (['imap_host', 'imap_port', 'smtp_host', 'smtp_port'] as $key) {
                if (($data[$key] ?? null) === null && ($preset[$key] ?? null) !== null) {
                    $data[$key] = $preset[$key];
                }
            }
        }

        if (isset($data['address'])) {
            $data['address'] = strtolower(trim((string) $data['address']));
        }

        if (($data['organization_certificate'] ?? '') !== '') {
            $parsed = function_exists('openssl_x509_parse') ? @openssl_x509_parse((string) $data['organization_certificate']) : false;

            if (! is_array($parsed)) {
                throw CertifiedMailException::invalid('certificate_invalid');
            }

            $data['organization_certificate_subject'] = mb_substr((string) ($parsed['name'] ?? ''), 0, 255);
        }

        if (isset($data['compliance_flags'])) {
            $data['compliance_flags'] = array_merge(['zertes' => false, 'oel_lp' => false, 'schkg' => false, 'lp' => false], array_intersect_key(array_map('boolval', (array) $data['compliance_flags']), ['zertes' => 1, 'oel_lp' => 1, 'schkg' => 1, 'lp' => 1]));
        }

        return $data;
    }
}
