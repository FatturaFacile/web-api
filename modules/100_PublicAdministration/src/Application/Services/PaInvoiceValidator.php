<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\Invoice;
use App\Services\ItalianSdi\FatturaPaBuilderService;
use InvalidArgumentException;
use Modules\PublicAdministration\Domain\ValueObjects\PaIssue;
use Modules\SDI\Services\FatturaPaSchemaValidator;

/**
 * The pre-flight of an invoice before it is signed and sent to SDI: the public administration rules (IPA, CIG / CUP, split payment, NSO reference), then the
 * file as it would be transmitted, checked against the official FatturaPA schema bundled with the application (no network access). The blocking rules come
 * back structured (code, field, line, localized message) so the form can highlight them.
 */
final class PaInvoiceValidator
{
    public function __construct(
        private readonly PaInvoiceGuard $guard,
        private readonly FatturaPaBuilderService $builder,
        private readonly FatturaPaSchemaValidator $schema,
        private readonly PaDictionary $dictionary,
    ) {}

    /**
     * @return array{valid: bool, format: string, public_administration: bool, issues: list<array{code: string, field: string, line: int|null, message: string}>, schema_errors: list<string>}
     */
    public function validate(Invoice $invoice): array
    {
        $invoice->loadMissing(['tenant', 'contact.addresses', 'items', 'declarationOfIntent', 'sourcePassiveInvoice', 'relatedInvoice']);

        $issues = $this->guard->issues($invoice);
        $schemaErrors = [];

        try {
            $xml = $this->builder->buildFatturaPaXml($invoice);
            $schemaErrors = $this->schema->errors($xml);
        } catch (InvalidArgumentException $e) {
            $issues[] = new PaIssue('xml_incomplete', 'invoice', null, ['detail' => $e->getMessage()]);
        }

        foreach ($schemaErrors as $error) {
            $issues[] = new PaIssue('xsd_violation', 'invoice', null, ['detail' => $error]);
        }

        return [
            'valid' => $issues === [],
            'format' => $this->builder->transmissionFormat($invoice),
            'public_administration' => $this->guard->appliesTo($invoice),
            'issues' => array_map(fn (PaIssue $issue): array => $this->describe($issue), $issues),
            'schema_errors' => $schemaErrors,
        ];
    }

    /**
     * @param  list<PaIssue>  $issues
     * @return array<string, list<string>> the messages by field, as a validation exception carries them
     */
    public function messages(array $issues): array
    {
        $messages = [];

        foreach ($issues as $issue) {
            $messages[$issue->field][] = $this->dictionary->error($issue->code, [...$issue->params, 'line' => $issue->line]);
        }

        return $messages;
    }

    /**
     * The schema violations of a file as the messages of a validation exception, keyed by the field "invoice".
     *
     * @param  list<string>  $errors
     * @return array<string, list<string>>
     */
    public function schemaMessages(array $errors): array
    {
        return ['invoice' => array_map(fn (string $error): string => $this->dictionary->error('xsd_violation', ['detail' => $error]), $errors)];
    }

    /**
     * @return array{code: string, field: string, line: int|null, message: string}
     */
    public function describe(PaIssue $issue): array
    {
        return [
            'code' => $issue->code,
            'field' => $issue->field,
            'line' => $issue->line,
            'message' => $this->dictionary->error($issue->code, [...$issue->params, 'line' => $issue->line]),
        ];
    }
}
