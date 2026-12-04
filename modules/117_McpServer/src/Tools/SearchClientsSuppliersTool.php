<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

use App\Models\Contact;
use Modules\McpServer\Protocol\McpContext;
use Modules\Procurement\Models\Supplier;

final class SearchClientsSuppliersTool extends AbstractTool
{
    public function name(): string
    {
        return 'search_clients_suppliers';
    }

    public function title(): string
    {
        return 'Search clients and suppliers';
    }

    public function description(): string
    {
        return 'Searches clients (contacts) and suppliers of the company by name, VAT number, fiscal code or email. The returned ids can be used by the invoice tools.';
    }

    public function inputSchema(): array
    {
        return [
            'type' => 'object',
            'additionalProperties' => false,
            'required' => ['query'],
            'properties' => [
                'query' => ['type' => 'string', 'minLength' => 2, 'maxLength' => 100],
                'kind' => ['type' => 'string', 'enum' => ['client', 'supplier', 'any'], 'description' => 'Restrict to clients or suppliers (default any).'],
                'limit' => $this->limitProperty(),
            ],
        ];
    }

    public function execute(array $arguments, McpContext $context): array
    {
        $term = $this->like((string) $arguments['query']);
        $kind = (string) ($arguments['kind'] ?? 'any');
        $limit = $this->limit($arguments);
        $results = [];

        if ($kind !== 'supplier') {
            $contacts = Contact::query()
                ->where(function ($q) use ($term): void {
                    $q->whereRaw('LOWER(company_name) LIKE ?', [$term])
                        ->orWhereRaw('LOWER(first_name) LIKE ?', [$term])
                        ->orWhereRaw('LOWER(last_name) LIKE ?', [$term])
                        ->orWhereRaw('LOWER(email) LIKE ?', [$term])
                        ->orWhereRaw('LOWER(vat_number) LIKE ?', [$term])
                        ->orWhereRaw('LOWER(fiscal_code) LIKE ?', [$term]);
                })
                ->orderBy('company_name')
                ->limit($limit)
                ->get();

            foreach ($contacts as $contact) {
                $results[] = [
                    'kind' => 'client',
                    'id' => $contact->id,
                    'name' => $contact->company_name ?: trim($contact->first_name.' '.$contact->last_name),
                    'contact_type' => $contact->type,
                    'vat_number' => $contact->vat_number,
                    'fiscal_code' => $contact->fiscal_code,
                    'email' => $contact->email,
                    'country' => $contact->country,
                    'sdi_code' => $contact->sdi_code,
                    'pec' => $contact->pec,
                ];
            }
        }

        if ($kind !== 'client') {
            $suppliers = Supplier::query()
                ->where(function ($q) use ($term): void {
                    $q->whereRaw('LOWER(company_name) LIKE ?', [$term])
                        ->orWhereRaw('LOWER(supplier_code) LIKE ?', [$term])
                        ->orWhereRaw('LOWER(vat_number) LIKE ?', [$term])
                        ->orWhereRaw('LOWER(fiscal_code) LIKE ?', [$term]);
                })
                ->orderBy('company_name')
                ->limit($limit)
                ->get();

            foreach ($suppliers as $supplier) {
                $results[] = [
                    'kind' => 'supplier',
                    'id' => $supplier->id,
                    'name' => $supplier->company_name,
                    'code' => $supplier->supplier_code,
                    'vat_number' => $supplier->vat_number,
                    'fiscal_code' => $supplier->fiscal_code,
                    'status' => $supplier->status,
                ];
            }
        }

        return ['count' => count($results), 'results' => array_slice($results, 0, $limit)];
    }
}
