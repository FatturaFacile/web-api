<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Queries;

use Modules\CollectionRemittances\Application\Services\MandateService;
use Modules\CollectionRemittances\Models\DirectDebitMandate;

/**
 * One mandate with its customer.
 */
final readonly class GetDirectDebitMandateDetailQuery
{
    public function __construct(private MandateService $mandates) {}

    public function __invoke(string $id): DirectDebitMandate
    {
        return $this->mandates->find($id);
    }
}
