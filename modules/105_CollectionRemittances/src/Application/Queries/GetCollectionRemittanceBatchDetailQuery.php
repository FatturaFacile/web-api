<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Queries;

use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;

/**
 * One batch with its bank account, credit line and items (customer, installment, mandate).
 */
final readonly class GetCollectionRemittanceBatchDetailQuery
{
    /**
     * @throws CollectionException batch_not_found
     */
    public function __invoke(string $id): CollectionRemittanceBatch
    {
        return CollectionRemittanceBatch::query()
            ->with(['bankAccount', 'creditLine', 'items.customer', 'items.installment', 'unpaids'])
            ->find($id) ?? throw CollectionException::because('batch_not_found', [], 404);
    }
}
