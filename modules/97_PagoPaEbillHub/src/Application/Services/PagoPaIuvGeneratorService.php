<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use App\Support\Database\TransactionLock;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use InvalidArgumentException;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Domain\Services\SanpCodes;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * Issues the IUV and the 18-digit notice number of a creditor institution (SANP v3.x, see SanpCodes for the algorithms): the progressive number is taken
 * from a per-creditor counter advanced under a `TransactionLock`, so two concurrent publications never share an IUV on any database; the unique index on
 * (creditor, IUV) is the final guard.
 */
final class PagoPaIuvGeneratorService
{
    /**
     * @return array{iuv: string, notice_number: string}
     *
     * @throws HubException identifier_invalid
     */
    public function next(PagoPaIntermediaryConfig $config): array
    {
        return DB::transaction(function () use ($config): array {
            return $this->build($config, $this->advance($config));
        });
    }

    /**
     * The identifiers of an explicit progressive number (no counter is touched): replays, imports of identifiers issued elsewhere, tests.
     *
     * @return array{iuv: string, notice_number: string}
     *
     * @throws HubException identifier_invalid
     */
    public function forProgressive(PagoPaIntermediaryConfig $config, int $progressive): array
    {
        return $this->build($config, $progressive);
    }

    /**
     * @return array{iuv: string, notice_number: string}
     */
    private function build(PagoPaIntermediaryConfig $config, int $progressive): array
    {
        try {
            return SanpCodes::build($config->aux_digit, $config->application_code, $config->segregation_code, $progressive);
        } catch (InvalidArgumentException $e) {
            throw HubException::because('identifier_invalid', ['reason' => $e->getMessage()]);
        }
    }

    private function advance(PagoPaIntermediaryConfig $config): int
    {
        TransactionLock::acquire('pagopa-iuv:'.$config->id);

        DB::table('pagopa_iuv_sequences')->insertOrIgnore([
            'id' => (string) Str::uuid7(), 'tenant_id' => $config->tenant_id, 'config_id' => $config->id, 'last_sequence' => 0, 'created_at' => now(), 'updated_at' => now(),
        ]);

        $next = (int) DB::table('pagopa_iuv_sequences')->where('config_id', $config->id)->value('last_sequence') + 1;
        DB::table('pagopa_iuv_sequences')->where('config_id', $config->id)->update(['last_sequence' => $next, 'updated_at' => now()]);

        return $next;
    }
}
