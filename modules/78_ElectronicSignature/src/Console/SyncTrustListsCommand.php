<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Console;

use Illuminate\Console\Command;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Models\SignatureTrustAnchor;
use Modules\ElectronicSignature\Services\Validation\TrustListService;

/**
 * Refreshes the trusted lists the signature validator checks certificate chains against: the EU List of Trusted Lists and the
 * Swiss ZertES trusted list. A list that is not configured is skipped; one that fails keeps its previous anchors.
 */
final class SyncTrustListsCommand extends Command
{
    protected $signature = 'signatures:sync-trust-lists {source? : eu_lotl or zertes_tsl, all when left out}';

    protected $description = 'Download the EU List of Trusted Lists and the Swiss ZertES trusted list for the signature validator';

    public function handle(TrustListService $trustLists): int
    {
        $requested = $this->argument('source');
        $sources = is_string($requested) && $requested !== '' ? [$requested] : SignatureTrustAnchor::Sources;
        $failed = false;

        foreach ($sources as $source) {
            try {
                $run = $trustLists->sync($source);
            } catch (SignatureException $exception) {
                $this->warn($source.': '.$exception->errorCode());
                $failed = $failed || is_string($requested);

                continue;
            }

            if ($run->status === 'ok') {
                $this->info($source.': '.$run->anchors_count.' trust anchors');
            } else {
                $this->error($source.': '.$run->error);
                $failed = true;
            }
        }

        return $failed ? self::FAILURE : self::SUCCESS;
    }
}
