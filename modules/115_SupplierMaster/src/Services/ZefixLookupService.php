<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Illuminate\Http\Client\PendingRequest;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Modules\SupplierMaster\Domain\ValueObjects\SwissUid;
use Throwable;

/**
 * Looks a Swiss company up in the Zefix federal commercial register (public REST service) by UID or by name: legal
 * seat, legal form and whether the company is active. Answers are cached; when the service is not configured or does not
 * answer, the result carries the formal check of the UID only (`status` = unavailable) so the master data can still be
 * saved.
 */
final readonly class ZefixLookupService
{
    /**
     * @return array{status: string, formal_valid: ?bool, company: ?array{name: string, uid: string, legal_seat: ?string, legal_form: ?string, active: bool}, candidates: list<array{name: string, uid: string, legal_seat: ?string, legal_form: ?string, active: bool}>, source: string}
     */
    public function lookup(?string $uid, ?string $name = null): array
    {
        $parsed = $uid !== null && trim($uid) !== '' ? SwissUid::tryFrom($uid) : null;
        $formal = $uid !== null && trim($uid) !== '' ? $parsed !== null : null;

        if ($formal === false) {
            return $this->result('invalid_uid', false, []);
        }

        if (! $this->isConfigured()) {
            return $this->result('unavailable', $formal, []);
        }

        $key = 'supplier_master:zefix:'.sha1(($parsed?->digits() ?? '').'|'.mb_strtolower(trim((string) $name)));

        $cached = Cache::get($key);

        if (is_array($cached)) {
            return $cached;
        }

        try {
            $companies = $parsed !== null ? $this->byUid($parsed) : $this->byName((string) $name);
        } catch (Throwable $exception) {
            report($exception);

            return $this->result('unavailable', $formal, []);
        }

        $result = $this->result($companies === [] ? 'not_found' : 'ok', $formal, $companies);

        Cache::put($key, $result, now()->addMinutes((int) config('supplier_master.lookups.cache_minutes', 1440)));

        return $result;
    }

    private function isConfigured(): bool
    {
        return filled(config('supplier_master.lookups.zefix.username')) && filled(config('supplier_master.lookups.zefix.password'));
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function byUid(SwissUid $uid): array
    {
        $response = $this->client()->get('/company/uid/'.$uid->digits());

        if ($response->status() === 404) {
            return [];
        }

        return $this->normalise($response->throw()->json());
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function byName(string $name): array
    {
        if (mb_strlen(trim($name)) < 3) {
            return [];
        }

        $response = $this->client()->post('/company/search', ['name' => trim($name), 'languageKey' => 'it', 'maxEntries' => 10, 'offset' => 0, 'activeOnly' => false]);

        return $this->normalise($response->throw()->json());
    }

    private function client(): PendingRequest
    {
        return Http::baseUrl((string) config('supplier_master.lookups.zefix.base_url'))
            ->withBasicAuth((string) config('supplier_master.lookups.zefix.username'), (string) config('supplier_master.lookups.zefix.password'))
            ->acceptJson()
            ->timeout((int) config('supplier_master.lookups.timeout_seconds', 8));
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function normalise(mixed $payload): array
    {
        $rows = is_array($payload) ? (array_is_list($payload) ? $payload : (isset($payload['list']) ? (array) $payload['list'] : [$payload])) : [];
        $companies = [];

        foreach ($rows as $row) {
            if (! is_array($row) || ! isset($row['name'])) {
                continue;
            }

            $uidDigits = preg_replace('/\D/', '', (string) ($row['uid'] ?? $row['uidFormatted'] ?? '')) ?? '';
            $form = data_get($row, 'legalForm.name.it') ?? data_get($row, 'legalForm.name.de') ?? data_get($row, 'legalForm.name.en') ?? data_get($row, 'legalForm.uid');

            $companies[] = [
                'name' => (string) $row['name'],
                'uid' => strlen($uidDigits) === 9 ? sprintf('CHE-%s.%s.%s', substr($uidDigits, 0, 3), substr($uidDigits, 3, 3), substr($uidDigits, 6, 3)) : (string) ($row['uidFormatted'] ?? ''),
                'legal_seat' => isset($row['legalSeat']) ? (string) $row['legalSeat'] : null,
                'legal_form' => $form === null ? null : (string) $form,
                'active' => strtoupper((string) ($row['status'] ?? 'ACTIVE')) === 'ACTIVE',
            ];
        }

        return $companies;
    }

    /**
     * @param  list<array<string, mixed>>  $companies
     * @return array{status: string, formal_valid: ?bool, company: ?array{name: string, uid: string, legal_seat: ?string, legal_form: ?string, active: bool}, candidates: list<array{name: string, uid: string, legal_seat: ?string, legal_form: ?string, active: bool}>, source: string}
     */
    private function result(string $status, ?bool $formal, array $companies): array
    {
        return [
            'status' => $status,
            'formal_valid' => $formal,
            'company' => $companies[0] ?? null,
            'candidates' => $companies,
            'source' => 'zefix',
        ];
    }
}
