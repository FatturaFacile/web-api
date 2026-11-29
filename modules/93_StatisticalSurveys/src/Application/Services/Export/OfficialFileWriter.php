<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Export;

use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer as XlsxWriter;
use XMLWriter;

/**
 * Renders an export document in the official file formats: Swissdec ELM statistics XML (wage structure with employee records), UST/BFS eSurvey XML,
 * ISTAT Indata XML, semicolon separated CSV (UST/BFS eSurvey and ISTAT) and ISTAT XLSX.
 */
final class OfficialFileWriter
{
    public function render(ExportDocument $document): string
    {
        return match ($document->format) {
            ExportFormat::SWISSDEC_ELM_XML => $this->swissdec($document),
            ExportFormat::UST_ESURVEY_XML => $this->esurvey($document),
            ExportFormat::ISTAT_INDATA_XML => $this->indata($document),
            ExportFormat::UST_CSV, ExportFormat::ISTAT_CSV => $this->csv($document),
            ExportFormat::ISTAT_XLSX => $this->xlsx($document),
        };
    }

    private function swissdec(ExportDocument $document): string
    {
        $xml = $this->start();
        $xml->startElementNs(null, 'ElmStatistics', 'http://www.swissdec.ch/schema/elm/statistics/2.0');
        $xml->writeAttribute('survey', $document->survey->value);
        $xml->writeAttribute('referenceYear', substr($document->period, 0, 4));
        $xml->writeAttribute('referenceMonth', '10');
        $xml->writeAttribute('run', (string) $document->runNumber);
        $this->respondent($xml, $document, 'Employer');
        $xml->startElement('Employees');
        $xml->writeAttribute('count', (string) count($document->records));

        foreach ($document->records as $record) {
            $xml->startElement('Employee');

            foreach ($record as $name => $value) {
                $xml->writeElement($this->camel((string) $name), $value === null ? '' : (is_float($value) ? ExportDocument::number($value) : (string) $value));
            }

            $xml->endElement();
        }

        $xml->endElement();
        $this->questionnaire($xml, $document, 'Totals', 'Section', 'Field');
        $xml->endElement();

        return $this->finish($xml);
    }

    private function esurvey(ExportDocument $document): string
    {
        $xml = $this->start();
        $xml->startElement('eSurvey');
        $xml->writeAttribute('authority', 'BFS');
        $xml->writeAttribute('survey', $document->survey->value);
        $xml->writeAttribute('period', $document->period);
        $xml->writeAttribute('run', (string) $document->runNumber);
        $xml->writeAttribute('generatedAt', $document->generatedAt);
        $this->respondent($xml, $document, 'Respondent');
        $this->questionnaire($xml, $document, 'Questionnaire', 'Section', 'Field');
        $xml->endElement();

        return $this->finish($xml);
    }

    private function indata(ExportDocument $document): string
    {
        $xml = $this->start();
        $xml->startElement('Indata');
        $xml->writeAttribute('ente', 'ISTAT');
        $xml->writeAttribute('rilevazione', $document->survey->value);
        $xml->writeAttribute('periodo', $document->period);
        $xml->writeAttribute('versione', (string) $document->runNumber);
        $xml->writeAttribute('generatoIl', $document->generatedAt);
        $this->respondent($xml, $document, 'Impresa');
        $this->questionnaire($xml, $document, 'Questionario', 'Quadro', 'Campo');
        $xml->endElement();

        return $this->finish($xml);
    }

    private function csv(ExportDocument $document): string
    {
        $handle = fopen('php://temp', 'r+');
        fwrite($handle, "\xEF\xBB\xBF");
        fputcsv($handle, ['record', 'survey', 'period', 'section', 'field', 'unit', 'scale', 'value'], ';', '"', '\\');

        foreach ($document->fields as $field) {
            fputcsv($handle, ['F', $document->survey->value, $document->period, $field['section'], $field['field'], $field['unit'], $field['scale'], ExportDocument::number($field['value'])], ';', '"', '\\');
        }

        if ($document->records !== []) {
            fputcsv($handle, array_merge(['record'], array_keys($document->records[0])), ';', '"', '\\');

            foreach ($document->records as $record) {
                fputcsv($handle, array_merge(['E'], array_map(static fn (mixed $v): string => $v === null ? '' : (is_float($v) ? ExportDocument::number($v) : (string) $v), array_values($record))), ';', '"', '\\');
            }
        }

        rewind($handle);

        return (string) stream_get_contents($handle);
    }

    private function xlsx(ExportDocument $document): string
    {
        $path = tempnam(sys_get_temp_dir(), 'istat');
        $writer = new XlsxWriter;
        $writer->openToFile($path);
        $writer->getCurrentSheet()->setName('Indata');
        $writer->addRow(Row::fromValues(['survey', 'period', 'section', 'field', 'unit', 'scale', 'value']));

        foreach ($document->fields as $field) {
            $writer->addRow(Row::fromValues([$document->survey->value, $document->period, $field['section'], $field['field'], $field['unit'], $field['scale'], $field['value']]));
        }

        $writer->close();
        $content = (string) file_get_contents($path);
        @unlink($path);

        return $content;
    }

    private function respondent(XMLWriter $xml, ExportDocument $document, string $element): void
    {
        $xml->startElement($element);

        foreach ($document->respondent as $name => $value) {
            $xml->writeElement($this->camel($name), $value);
        }

        $xml->endElement();
    }

    private function questionnaire(XMLWriter $xml, ExportDocument $document, string $root, string $section, string $field): void
    {
        $xml->startElement($root);

        foreach ($document->sections() as $code => $fields) {
            $xml->startElement($section);
            $xml->writeAttribute('code', $code);

            foreach ($fields as $row) {
                $xml->startElement($field);
                $xml->writeAttribute('code', $row['field']);
                $xml->writeAttribute('unit', $row['unit']);
                $xml->writeAttribute('scale', (string) $row['scale']);
                $xml->text(ExportDocument::number($row['value']));
                $xml->endElement();
            }

            $xml->endElement();
        }

        $xml->endElement();
    }

    private function start(): XMLWriter
    {
        $xml = new XMLWriter;
        $xml->openMemory();
        $xml->setIndent(true);
        $xml->startDocument('1.0', 'UTF-8');

        return $xml;
    }

    private function finish(XMLWriter $xml): string
    {
        $xml->endDocument();

        return $xml->outputMemory();
    }

    private function camel(string $name): string
    {
        return lcfirst(str_replace(' ', '', ucwords(str_replace('_', ' ', $name))));
    }
}
