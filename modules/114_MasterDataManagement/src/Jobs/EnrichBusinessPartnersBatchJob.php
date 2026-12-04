<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Jobs;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\RateLimiter;
use Modules\MasterDataManagement\Application\Services\PartnerDuplicateFinder;
use Modules\MasterDataManagement\Application\Services\PartnerRegistryEnricher;
use Modules\MasterDataManagement\Application\Services\PartnerSearchKeys;
use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;
use Modules\MasterDataManagement\Models\MasterDataDeduplicationCandidate;

/**
 * Batch enrichment and duplicate scan of the partners of one tenant. Queued, chunked and rate limited: each run handles one chunk of partners (ordered by
 * id, resumed from `afterId`), certifies them against the registries within the per-minute call budget, records the duplicates it finds in the review queue
 * and queues the next chunk. When the call budget is spent it queues the continuation one minute later, from the partner it stopped at.
 */
final class EnrichBusinessPartnersBatchJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 3;

    public int $timeout = 300;

    public function __construct(
        public readonly string $tenantId,
        public readonly bool $enrich = true,
        public readonly bool $scanDuplicates = true,
        public readonly ?string $afterId = null,
        public readonly ?string $runId = null,
    ) {
        $this->onQueue((string) config('mdm.batch.queue', 'default'));
    }

    public function handle(PartnerSearchKeys $keys, PartnerRegistryEnricher $enricher, PartnerDuplicateFinder $finder, TenantContext $context): void
    {
        $tenant = Tenant::query()->find($this->tenantId);
        if (! $tenant instanceof Tenant) {
            return;
        }

        $context->runWithTenant($tenant, function () use ($keys, $enricher, $finder): void {
            if ($this->afterId === null) {
                $keys->backfill($this->tenantId);
            }

            $chunk = max(1, (int) config('mdm.batch.chunk_size', 50));
            $partners = Contact::query()
                ->where('tenant_id', $this->tenantId)
                ->whereNull('merged_into_partner_id')
                ->when($this->afterId !== null, fn ($query) => $query->where('id', '>', $this->afterId))
                ->orderBy('id')
                ->limit($chunk)
                ->get();

            $limiterKey = 'mdm:batch:'.$this->tenantId;
            $perMinute = max(1, (int) config('mdm.batch.registry_calls_per_minute', 30));
            $reverifyBefore = now()->subDays((int) config('mdm.batch.reverify_after_days', 90));
            $cursor = $this->afterId;

            foreach ($partners as $partner) {
                if ($this->enrich && ($partner->registry_last_verified_at === null || $partner->registry_last_verified_at->lt($reverifyBefore)) && $enricher->lookupTerm($partner) !== null) {
                    if (RateLimiter::tooManyAttempts($limiterKey, $perMinute)) {
                        $this->continueFrom($cursor, RateLimiter::availableIn($limiterKey));

                        return;
                    }

                    RateLimiter::hit($limiterKey, 60);
                    try {
                        $enricher->enrich($partner);
                    } catch (\Throwable $exception) {
                        Log::warning('MDM batch enrichment failed for a partner', ['partner_id' => (string) $partner->getKey(), 'error' => $exception->getMessage()]);
                    }
                }

                if ($this->scanDuplicates) {
                    $this->scan($partner, $finder);
                }

                $cursor = (string) $partner->getKey();
            }

            if ($partners->count() === $chunk && $cursor !== null) {
                $this->continueFrom($cursor, 0);

                return;
            }

            Cache::put($this->progressKey(), ['finished_at' => now()->toIso8601String()], 86400);
        });
    }

    private function scan(Contact $partner, PartnerDuplicateFinder $finder): void
    {
        $payload = $partner->only(['company_name', 'first_name', 'last_name', 'vat_number', 'uid_number', 'fiscal_code', 'email', 'phone']);
        $payload['iban'] = $partner->iban;

        foreach ($finder->find($this->tenantId, $payload, (string) $partner->getKey()) as ['partner' => $other, 'match' => $match]) {
            $pair = [(string) $partner->getKey(), (string) $other->getKey()];

            $known = MasterDataDeduplicationCandidate::query()
                ->where('tenant_id', $this->tenantId)
                ->where(fn ($query) => $query
                    ->where(fn ($q) => $q->where('existing_partner_id', $pair[0])->where('other_partner_id', $pair[1]))
                    ->orWhere(fn ($q) => $q->where('existing_partner_id', $pair[1])->where('other_partner_id', $pair[0])))
                ->exists();

            if ($known) {
                continue;
            }

            MasterDataDeduplicationCandidate::create([
                'tenant_id' => $this->tenantId,
                'existing_partner_id' => $pair[0],
                'other_partner_id' => $pair[1],
                'incoming_partner_payload' => array_filter($other->only(['company_name', 'first_name', 'last_name', 'vat_number', 'uid_number', 'fiscal_code', 'email', 'phone', 'type', 'country']), static fn (mixed $v): bool => $v !== null),
                'similarity_score_percentage' => $match->similarityScorePercentage,
                'match_reasons' => $match->reasonValues(),
                'source' => 'batch_scan',
                'resolution_action' => ResolutionAction::Pending->value,
            ]);
        }
    }

    private function continueFrom(?string $cursor, int $delaySeconds): void
    {
        $next = new self($this->tenantId, $this->enrich, $this->scanDuplicates, $cursor, $this->runId);
        $delaySeconds > 0 ? dispatch($next->delay($delaySeconds)) : dispatch($next);
    }

    private function progressKey(): string
    {
        return 'mdm:batch:last:'.$this->tenantId;
    }
}
