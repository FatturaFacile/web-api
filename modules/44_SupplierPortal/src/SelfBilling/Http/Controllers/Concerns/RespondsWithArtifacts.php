<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Controllers\Concerns;

use Illuminate\Http\Response;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingArtifactStore;

/**
 * Download of a stored artefact (xml, pdf or json) of a run, always as an attachment and never sniffed by the browser.
 */
trait RespondsWithArtifacts
{
    private function artifactResponse(SelfBillingArtifactStore $store, SelfBillingRun $run, string $format): Response
    {
        $content = $store->get($run, $format);
        abort_if($content === null, 404);

        return response($content, 200, [
            'Content-Type' => SelfBillingArtifactStore::Mime[$format],
            'Content-Disposition' => 'attachment; filename="'.$store->fileName($run, $format).'"',
            'X-Content-Type-Options' => 'nosniff',
            'Cache-Control' => 'private, no-store',
        ]);
    }
}
