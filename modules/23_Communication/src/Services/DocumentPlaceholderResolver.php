<?php

declare(strict_types=1);

namespace Modules\Communication\Services;

use App\Models\Invoice;
use App\Models\Quote;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Validation\ValidationException;

/**
 * Knows the dynamic placeholders a message or letter template can use (`{{ client_name }}`, `{{ invoice_number }}`...),
 * fills them from an invoice or a quote of the active company, and provides sample values for a live preview without a
 * document. Values are plain text: the renderer never interprets them.
 */
final readonly class DocumentPlaceholderResolver
{
    /**
     * Placeholder name => [group, sample value]. The description of each one is the translation key
     * `communication_placeholders.<name>`.
     *
     * @var array<string, array{0: string, 1: string}>
     */
    private const array Catalogue = [
        'client_name' => ['client', 'Rossi Impianti SA'],
        'client_email' => ['client', 'amministrazione@rossi-impianti.example'],
        'client_vat_number' => ['client', 'CHE-123.456.789'],
        'document_number' => ['document', 'INV-2027-0042'],
        'invoice_number' => ['document', 'INV-2027-0042'],
        'quote_number' => ['document', 'QT-2027-0007'],
        'document_date' => ['document', '2027-03-15'],
        'due_date' => ['document', '2027-04-14'],
        'total' => ['document', '1250.00'],
        'currency' => ['document', 'CHF'],
        'balance_due' => ['document', '1250.00'],
        'company_name' => ['company', 'Acme Servizi Sagl'],
        'today' => ['company', '2027-03-20'],
        'note' => ['message', ''],
        // Kept for the templates written before the dynamic placeholders existed.
        'number' => ['legacy', 'INV-2027-0042'],
        'contact_name' => ['legacy', 'Rossi Impianti SA'],
    ];

    public function __construct(private TenantContext $tenantContext) {}

    /**
     * @return list<array{name: string, group: string, sample: string}>
     */
    public function catalogue(): array
    {
        $entries = [];

        foreach (self::Catalogue as $name => [$group, $sample]) {
            $entries[] = ['name' => $name, 'group' => $group, 'sample' => $sample];
        }

        return $entries;
    }

    /**
     * Sample values for every known placeholder.
     *
     * @return array<string, string>
     */
    public function samples(): array
    {
        return array_map(static fn (array $entry): string => $entry[1], self::Catalogue);
    }

    /**
     * The values of a document of the active company.
     *
     * @return array<string, string>
     *
     * @throws ValidationException when the document type is unknown
     */
    public function forDocument(string $documentType, string $documentId, ?string $note = null): array
    {
        $document = match ($documentType) {
            'invoice' => Invoice::query()->with('contact')->findOrFail($documentId),
            'quote' => Quote::query()->with('contact')->findOrFail($documentId),
            default => throw ValidationException::withMessages(['document_type' => __('communication_errors.template.unknown_document_type')]),
        };

        return $this->fromModel($document, $documentType, $note);
    }

    /**
     * @return array<string, string>
     */
    public function fromModel(Model $document, string $documentType, ?string $note = null): array
    {
        $contact = $document->getRelationValue('contact');
        $clientName = (string) ($contact?->company_name ?: trim((string) $contact?->first_name.' '.(string) $contact?->last_name));
        $number = (string) ($documentType === 'invoice' ? $document->getAttribute('invoice_number') : $document->getAttribute('quote_number'));
        $dueDate = $documentType === 'invoice' ? $document->getAttribute('due_date') : $document->getAttribute('valid_until');
        $total = (string) $document->getAttribute('total_gross');
        $balance = $document instanceof Invoice ? $document->outstandingAmount() : $total;

        return [
            'client_name' => $clientName,
            'client_email' => (string) $contact?->email,
            'client_vat_number' => $contact === null ? '' : (string) $contact->vat_number,
            'document_number' => $number,
            'invoice_number' => $documentType === 'invoice' ? $number : '',
            'quote_number' => $documentType === 'quote' ? $number : '',
            'document_date' => (string) $document->getAttribute('date')?->toDateString(),
            'due_date' => (string) $dueDate?->toDateString(),
            'total' => $total,
            'currency' => (string) $document->getAttribute('currency'),
            'balance_due' => $balance,
            'company_name' => $this->companyName(),
            'today' => now()->toDateString(),
            'note' => (string) $note,
            'number' => $number,
            'contact_name' => $clientName,
        ];
    }

    public function companyName(): string
    {
        $tenant = $this->tenantContext->getTenant();

        return (string) ($tenant?->legal_name ?: $tenant?->name);
    }
}
