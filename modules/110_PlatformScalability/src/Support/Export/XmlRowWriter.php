<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support\Export;

use XMLWriter;

/**
 * <export><row><column>value</column>...</row>...</export>, flushed to the stream every row so memory stays flat. Control characters illegal in XML
 * 1.0 are removed from the values.
 */
final class XmlRowWriter implements RowWriter
{
    private ?XMLWriter $xml = null;

    public function mime(): string
    {
        return 'application/xml; charset=UTF-8';
    }

    public function extension(): string
    {
        return 'xml';
    }

    public function begin($stream, array $columns): void
    {
        $this->xml = new XMLWriter;
        $this->xml->openMemory();
        $this->xml->startDocument('1.0', 'UTF-8');
        $this->xml->startElement('export');
        $this->flush($stream);
    }

    public function row($stream, array $row): void
    {
        $xml = $this->xml();
        $xml->startElement('row');

        foreach ($row as $column => $value) {
            $name = preg_replace('/[^A-Za-z0-9_]/', '_', (string) $column) ?? 'column';
            $xml->startElement($name === '' || ctype_digit($name[0]) ? '_'.$name : $name);

            if ($value !== null) {
                $xml->text($this->clean(is_bool($value) ? ($value ? '1' : '0') : (string) $value));
            }

            $xml->endElement();
        }

        $xml->endElement();
        $this->flush($stream);
    }

    public function end($stream): void
    {
        $xml = $this->xml();
        $xml->endElement();
        $xml->endDocument();
        $this->flush($stream);
    }

    private function xml(): XMLWriter
    {
        return $this->xml ?? throw new \LogicException('begin() was not called.');
    }

    /**
     * @param  resource  $stream
     */
    private function flush($stream): void
    {
        fwrite($stream, $this->xml()->flush(true));
    }

    private function clean(string $value): string
    {
        return preg_replace('/[^\x{9}\x{A}\x{D}\x{20}-\x{D7FF}\x{E000}-\x{FFFD}\x{10000}-\x{10FFFF}]/u', '', $value) ?? '';
    }
}
