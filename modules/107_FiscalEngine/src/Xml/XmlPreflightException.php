<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml;

use RuntimeException;

/**
 * Thrown when a document fails its schema before signing or transmission. Callers map it to their own error type.
 */
final class XmlPreflightException extends RuntimeException
{
    public function __construct(public readonly XmlPreflightReport $report)
    {
        parent::__construct(__('fiscal_engine.errors.xml_schema_invalid', [
            'schema' => $report->schema,
            'count' => count($report->errors),
            'first' => $report->errors[0] ?? '',
        ]));
    }

    /**
     * @return list<string>
     */
    public function errors(): array
    {
        return $this->report->errors;
    }
}
