<?php

declare(strict_types=1);

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Str;
use Modules\HumanResources\Models\BorderMunicipality;

/**
 * Seeds official Italian border municipalities within 20 km of Swiss cantons
 * (Ticino, Grigioni, Vallese) per the 1974 and 2023/2024 CH-IT Fiscal Agreements.
 */
final class BorderMunicipalitySeeder extends Seeder
{
    public function run(): void
    {
        $municipalities = [
            // Varese (VA) -> Ticino (TI)
            ['012025', 'Brissago-Valtravaglia', 'VA', 'TI'],
            ['012032', 'Cadegliano-Viconago', 'VA', 'TI'],
            ['012034', 'Cantevria', 'VA', 'TI'],
            ['012042', 'Clivio', 'VA', 'TI'],
            ['012054', 'Cremenaga', 'VA', 'TI'],
            ['012061', 'Dumenza', 'VA', 'TI'],
            ['012071', 'Gaggiolo', 'VA', 'TI'],
            ['012084', 'Induno Olona', 'VA', 'TI'],
            ['012089', 'Lavena Ponte Tresa', 'VA', 'TI'],
            ['012092', 'Luino', 'VA', 'TI'],
            ['012095', 'Maccagno con Pino e Veddasca', 'VA', 'TI'],
            ['012096', 'Malnate', 'VA', 'TI'],
            ['012104', 'Marchirolo', 'VA', 'TI'],
            ['012113', 'Porto Ceresio', 'VA', 'TI'],
            ['012119', 'Saltrio', 'VA', 'TI'],
            ['012133', 'Varese', 'VA', 'TI'],
            ['012136', 'Viggiù', 'VA', 'TI'],

            // Como (CO) -> Ticino (TI) / Grigioni (GR)
            ['013019', 'Bizzarone', 'CO', 'TI'],
            ['013037', 'Campione d\'Italia', 'CO', 'TI'],
            ['013050', 'Cernobbio', 'CO', 'TI'],
            ['013075', 'Como', 'CO', 'TI'],
            ['013095', 'Faloppio', 'CO', 'TI'],
            ['013118', 'Gravedona ed Uniti', 'CO', 'GR'],
            ['013144', 'Maslianico', 'CO', 'TI'],
            ['013163', 'Olgiate Comasco', 'CO', 'TI'],
            ['013188', 'Porlezza', 'CO', 'TI'],
            ['013199', 'Ronago', 'CO', 'TI'],
            ['013205', 'San Fermo della Battaglia', 'CO', 'TI'],
            ['013227', 'Uggiate-Trevano', 'CO', 'TI'],
            ['013236', 'Valsolda', 'CO', 'TI'],

            // Verbano-Cusio-Ossola (VB) -> Ticino (TI) / Vallese (VS)
            ['103006', 'Baceno', 'VB', 'VS'],
            ['103016', 'Cannobio', 'VB', 'TI'],
            ['103025', 'Crevoladossola', 'VB', 'VS'],
            ['103027', 'Crodo', 'VB', 'VS'],
            ['103028', 'Domodossola', 'VB', 'VS'],
            ['103031', 'Formazza', 'VB', 'VS'],
            ['103042', 'Malesco', 'VB', 'TI'],
            ['103057', 'Re', 'VB', 'TI'],
            ['103064', 'Santa Maria Maggiore', 'VB', 'TI'],
            ['103066', 'Trasquera', 'VB', 'VS'],
            ['103071', 'Varzo', 'VB', 'VS'],
            ['103072', 'Verbania', 'VB', 'TI'],

            // Sondrio (SO) -> Grigioni (GR)
            ['014007', 'Bormio', 'SO', 'GR'],
            ['014018', 'Chiavenna', 'SO', 'GR'],
            ['014037', 'Livigno', 'SO', 'GR'],
            ['014061', 'Sondrio', 'SO', 'GR'],
            ['014066', 'Tirano', 'SO', 'GR'],
            ['014073', 'Villa di Chiavenna', 'SO', 'GR'],
            ['014074', 'Villa di Tirano', 'SO', 'GR'],

            // Lecco (LC) -> Grigioni (GR)
            ['097023', 'Colico', 'LC', 'GR'],
            ['097029', 'Dervio', 'LC', 'GR'],
        ];

        foreach ($municipalities as [$istatCode, $name, $province, $canton]) {
            BorderMunicipality::query()->updateOrCreate(
                ['istat_code' => $istatCode],
                [
                    'id' => (string) Str::uuid(),
                    'municipality_name' => $name,
                    'province_code' => $province,
                    'canton_code' => $canton,
                    'is_within_20km' => true,
                    'agreement_list_version' => '2024',
                ]
            );
        }
    }
}
