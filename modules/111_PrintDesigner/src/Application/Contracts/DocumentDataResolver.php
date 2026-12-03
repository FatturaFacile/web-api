<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Contracts;

use Modules\PrintDesigner\Application\Support\RenderDocument;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;

/**
 * Loads a stored tenant document into the data a template renders. The recipient's language comes from the master record of the customer or supplier,
 * never from the operator.
 */
interface DocumentDataResolver
{
    public function supports(DocumentType $type): bool;

    /**
     * @throws PrintDesignerException when the document does not exist in the active tenant
     */
    public function resolve(string $documentId, ?TenantLetterheadProfile $brand = null, bool $withXml = false): RenderDocument;

    /**
     * Documents of the tenant a designer can pick for a preview.
     *
     * @return list<array{id: string, number: string, label: string, language: string}>
     */
    public function lookup(?string $search, int $limit = 20): array;
}
