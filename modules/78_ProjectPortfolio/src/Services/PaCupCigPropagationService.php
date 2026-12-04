<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\ProjectPortfolio\Enums\PaDocumentType;
use Modules\ProjectPortfolio\Models\Project;

final class PaCupCigPropagationService
{
    /**
     * Propagate project CUP/CIG and PA contract/convention metadata to linked
     * Purchase Orders (Mod 046) and Active Electronic Invoices / FatturaPA (Mod 026).
     *
     * @return array{purchase_orders_updated: int, invoices_updated: int, xml_block: string}
     */
    public function propagate(Project $project): array
    {
        $poUpdated = 0;
        $invUpdated = 0;

        if ($project->cup_code === null && $project->cig_code === null) {
            return [
                'purchase_orders_updated' => 0,
                'invoices_updated' => 0,
                'xml_block' => '',
            ];
        }

        if (Schema::hasTable('purchase_orders') && Schema::hasColumn('purchase_orders', 'project_id')) {
            $poPayload = array_filter([
                'cup_code' => Schema::hasColumn('purchase_orders', 'cup_code') ? $project->cup_code : null,
                'cig_code' => Schema::hasColumn('purchase_orders', 'cig_code') ? $project->cig_code : null,
            ], static fn (mixed $v): bool => $v !== null);

            if ($poPayload !== []) {
                $poUpdated = DB::table('purchase_orders')
                    ->where('tenant_id', $project->tenant_id)
                    ->where('project_id', $project->id)
                    ->update($poPayload);
            }
        }

        if (Schema::hasTable('invoices') && Schema::hasColumn('invoices', 'project_id')) {
            $invPayload = array_filter([
                'cup_code' => Schema::hasColumn('invoices', 'cup_code') ? $project->cup_code : null,
                'cig_code' => Schema::hasColumn('invoices', 'cig_code') ? $project->cig_code : null,
            ], static fn (mixed $v): bool => $v !== null);

            if ($invPayload !== []) {
                $invUpdated = DB::table('invoices')
                    ->where('tenant_id', $project->tenant_id)
                    ->where('project_id', $project->id)
                    ->update($invPayload);
            }
        }

        $xmlBlock = $this->buildFatturaPaXmlBlock($project);

        return [
            'purchase_orders_updated' => $poUpdated,
            'invoices_updated' => $invUpdated,
            'xml_block' => $xmlBlock,
        ];
    }

    public function buildFatturaPaXmlBlock(Project $project): string
    {
        if ($project->cup_code === null && $project->cig_code === null) {
            return '';
        }

        $tag = $project->pa_document_type === PaDocumentType::DatiConvenzione
            ? 'DatiConvenzione'
            : 'DatiContratto';

        $idDocumento = $tag === 'DatiConvenzione'
            ? ($project->convention_code ?? $project->project_code)
            : ($project->contract_number ?? $project->project_code);

        $lines = ["<{$tag}>"];
        $lines[] = '  <IdDocumento>'.htmlspecialchars((string) $idDocumento, ENT_XML1).'</IdDocumento>';
        if ($project->cup_code !== null && $project->cup_code !== '') {
            $lines[] = '  <CodiceCUP>'.htmlspecialchars($project->cup_code, ENT_XML1).'</CodiceCUP>';
        }
        if ($project->cig_code !== null && $project->cig_code !== '') {
            $lines[] = '  <CodiceCIG>'.htmlspecialchars($project->cig_code, ENT_XML1).'</CodiceCIG>';
        }
        $lines[] = "</{$tag}>";

        return implode("\n", $lines);
    }
}
