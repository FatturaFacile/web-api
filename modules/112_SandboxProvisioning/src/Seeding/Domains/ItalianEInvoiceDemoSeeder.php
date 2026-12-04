<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use App\Models\Invoice;
use App\Services\ItalianSdi\FatturaPaBuilderService;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SDI\Services\FatturaPaSchemaValidator;
use Modules\SDI\Services\SdiFileNamer;

/**
 * FatturaPA e-invoices of the Italian company: the real FatturaPA builder renders the XML of every invoice and credit note (FPA12 for the public
 * administration, FPR12 for private customers), the file name comes from the tenant counter and the SDI lifecycle is stored as a simulated status
 * row (invoice_sdi_metadata). Nothing is ever transmitted: the statuses are simulated outcomes (delivered, accepted by the public body, one
 * "not delivered" to show the manual recovery, the most recent ones still "sending").
 */
final class ItalianEInvoiceDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'sdi_einvoices';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $builder = app(FatturaPaBuilderService::class);
        $validator = app(FatturaPaSchemaValidator::class);
        $namer = app(SdiFileNamer::class);
        $tenant = $context->tenant->fresh() ?? $context->tenant;

        $rows = [];
        $invalid = 0;
        $docs = (array) $context->get('sales.invoices', []);
        usort($docs, static fn (array $a, array $b): int => $a['date']->toDateString() <=> $b['date']->toDateString());

        $notDelivered = intdiv(count($docs), 3);
        foreach ($docs as $i => $doc) {
            if ($doc['is_export']) {
                // The EU sale goes through the SDI too (destination code 0000000); it is kept like the others.
            }
            $invoice = Invoice::query()->with(['items', 'contact'])->find($doc['id']);
            if ($invoice === null) {
                continue;
            }
            $name = $namer->next($tenant);
            $xml = $builder->buildFatturaPaXml($invoice, $name['progressive']);
            if ($validator->errors($xml) !== []) {
                $invalid++;
            }

            $ageDays = (int) $doc['date']->diffInDays($context->anchorDate);
            $status = match (true) {
                $ageDays <= 2 => 'sending',
                $i === $notDelivered && ! $doc['is_pa'] => 'not_delivered',
                $doc['is_pa'] => 'accepted',
                default => 'delivered',
            };
            $sentAt = $doc['date']->setTime(16, 30);
            $rows[] = [
                'id' => $context->id('sdi-metadata-'.$doc['id']),
                'tenant_id' => $context->tenantId(),
                'invoice_id' => $doc['id'],
                'transmission_format' => $doc['is_pa'] ? 'FPA12' : 'FPR12',
                'sdi_identifier' => $status === 'sending' ? null : (string) (4_800_000_000 + $i * 17 + crc32($doc['id']) % 1000),
                'sdi_status' => $status,
                'file_name' => $name['file_name'],
                'xml_content' => $xml,
                'sent_at' => $sentAt->toDateTimeString(),
                'delivered_at' => in_array($status, ['delivered', 'accepted'], true) ? $sentAt->addMinutes(3)->toDateTimeString() : null,
            ];
        }
        $context->put('sdi.invalid_xml_count', $invalid);

        return DemoDb::insert($context, 'invoice_sdi_metadata', $rows);
    }
}
