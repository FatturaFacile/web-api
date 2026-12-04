<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Services;

use Modules\PrintDesigner\Application\Contracts\DocumentDataResolver;
use Modules\PrintDesigner\Domain\Enums\DocumentType;

/**
 * The real documents of the tenant a designer can pick for a preview (invoices and delivery notes).
 */
final class DocumentLookupService
{
    /**
     * @param  iterable<DocumentDataResolver>  $resolvers
     */
    public function __construct(private readonly iterable $resolvers) {}

    /**
     * @return list<array{id: string, number: string, label: string, language: string}>
     */
    public function lookup(DocumentType $type, ?string $search): array
    {
        foreach ($this->resolvers as $resolver) {
            if ($resolver->supports($type)) {
                return $resolver->lookup($search);
            }
        }

        return [];
    }
}
